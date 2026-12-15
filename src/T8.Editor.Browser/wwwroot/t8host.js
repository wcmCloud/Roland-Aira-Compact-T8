// Page helpers for the T-8 editor's browser build: Web Audio output, file pick/download, localStorage and
// the File System Access API for the T-8 drive. Imported by main.js and called from C# through [JSImport].

let exports_ = null;
export function setExports(e) {
  exports_ = e;
  // Read-only state snapshot (JSON) for automated checks: the editor draws to a canvas, so there is no DOM to inspect.
  window.__t8snapshot = () => JSON.parse(e.T8.Editor.Browser.BrowserDiagnostics.Snapshot());
}
const pump = (frames) => exports_.T8.Editor.Browser.BrowserAudioDevice.Pump(frames);

// ---------------------------------------------------------------------------------------------------------
// Audio. C# renders float stereo at 48 kHz in blocks. The blocks are resampled here if the AudioContext does
// not run at 48 kHz, and posted to an AudioWorklet that plays them from a queue. No SharedArrayBuffer is used.
// ---------------------------------------------------------------------------------------------------------

const SOURCE_RATE = 48000;
const BLOCK = 512;               // frames per block rendered by C# (10.7 ms)
const TARGET_BUFFER_SECONDS = 0.15;

const workletSource = `
class T8Ring extends AudioWorkletProcessor {
  constructor() {
    super();
    this.queue = []; this.cur = null; this.pos = 0;
    this.played = 0; this.queued = 0; this.started = false;
    this.underrunEvents = 0; this.underrunFrames = 0; this.inUnderrun = false; this.quanta = 0;
    this.port.onmessage = (e) => {
      const m = e.data;
      if (m.t === 'b') { this.queue.push(m.d); this.queued += m.d.length >> 1; this.started = true; }
      else if (m.t === 'flush') { this.queue = []; this.cur = null; this.queued = 0; }
    };
  }
  process(inputs, outputs) {
    const out = outputs[0], L = out[0], R = out.length > 1 ? out[1] : out[0];
    const n = L.length;
    let i = 0;
    while (i < n) {
      if (this.cur === null) {
        this.cur = this.queue.shift() || null; this.pos = 0;
        if (this.cur === null) break;
      }
      const cur = this.cur, frames = cur.length >> 1;
      const take = Math.min(n - i, frames - this.pos);
      for (let k = 0; k < take; k++) { const p = (this.pos + k) << 1; L[i + k] = cur[p]; R[i + k] = cur[p + 1]; }
      i += take; this.pos += take; this.played += take; this.queued -= take;
      if (this.pos >= frames) this.cur = null;
    }
    if (i < n) {
      for (let k = i; k < n; k++) { L[k] = 0; R[k] = 0; }
      if (this.started) {
        this.underrunFrames += n - i;
        if (!this.inUnderrun) { this.underrunEvents++; this.inUnderrun = true; }
      }
    } else this.inUnderrun = false;
    if ((this.quanta++ & 3) === 0)
      this.port.postMessage({ played: this.played, queued: this.queued, ue: this.underrunEvents, uf: this.underrunFrames });
    return true;
  }
}
registerProcessor('t8-ring', T8Ring);
`;

export const audioStats = {
  state: 'none', contextRate: 0, blocks: 0, sentFrames: 0, playedFrames: 0, queuedFrames: 0,
  underrunEvents: 0, underrunFrames: 0, nonSilentBlocks: 0, maxBlockRms: 0, maxPeak: 0, renderMsTotal: 0, renderMsMax: 0,
  pumpCalls: 0, error: null,
};
window.__t8audio = audioStats;
window.__t8audioAnalyse = () => {
  if (!audio || !audio.analyser) return null;
  const data = new Float32Array(audio.analyser.fftSize);
  audio.analyser.getFloatTimeDomainData(data);
  let sum = 0, peak = 0;
  for (const v of data) { sum += v * v; peak = Math.max(peak, Math.abs(v)); }
  return { rms: Math.sqrt(sum / data.length), peak };
};

let audio = null;

export async function audioStart() {
  if (audio) return;
  // ?audiorate=44100 asks for another context rate, to exercise the resampling path.
  const requested = Number(new URLSearchParams(location.search).get('audiorate')) || SOURCE_RATE;
  const ctx = new AudioContext({ sampleRate: requested, latencyHint: 'interactive' });
  const a = audio = { ctx, node: null, analyser: null, timer: 0, rateRatio: SOURCE_RATE / ctx.sampleRate, phase: 0,
                      lastL: 0, lastR: 0, destSent: 0, played: 0, closed: false, blockBuf: null };
  audioStats.state = 'starting'; audioStats.contextRate = ctx.sampleRate;
  try {
    const url = URL.createObjectURL(new Blob([workletSource], { type: 'text/javascript' }));
    await ctx.audioWorklet.addModule(url);
    URL.revokeObjectURL(url);
    if (a.closed) return;
    a.node = new AudioWorkletNode(ctx, 't8-ring', { numberOfInputs: 0, numberOfOutputs: 1, outputChannelCount: [2] });
    a.analyser = ctx.createAnalyser(); a.analyser.fftSize = 2048;
    a.node.connect(a.analyser); a.analyser.connect(ctx.destination);
    a.node.port.onmessage = (e) => {
      const m = e.data;
      a.played = m.played;
      audioStats.playedFrames = m.played; audioStats.queuedFrames = m.queued;
      audioStats.underrunEvents = m.ue; audioStats.underrunFrames = m.uf;
    };
    await ctx.resume();
    audioStats.state = ctx.state;
    ctx.onstatechange = () => { audioStats.state = ctx.state; };
    // Keep about 150 ms queued. setInterval is throttled in background tabs; that shows up as underruns.
    const target = Math.round(TARGET_BUFFER_SECONDS * ctx.sampleRate);
    a.timer = setInterval(() => {
      if (a.closed || ctx.state !== 'running') return;
      let guard = 0;
      while (a.destSent - a.played < target && guard++ < 16) {
        const t0 = performance.now();
        pump(BLOCK);
        const dt = performance.now() - t0;
        audioStats.pumpCalls++; audioStats.renderMsTotal += dt; audioStats.renderMsMax = Math.max(audioStats.renderMsMax, dt);
      }
    }, 8);
  } catch (error) {
    audioStats.state = 'error'; audioStats.error = String(error && error.message || error);
    throw error;
  }
}

// Called by C# with a freshly rendered block of interleaved stereo float samples (a view into wasm memory).
export function audioPost(view, frames) {
  const a = audio;
  if (!a || !a.node || a.closed) return;
  const bits = view.slice();                     // copy out of wasm memory (the bytes are float32)
  const src = new Float32Array(bits.buffer, bits.byteOffset, bits.length);
  let peak = 0, sum = 0;
  for (let i = 0; i < src.length; i++) { const v = src[i]; sum += v * v; const av = Math.abs(v); if (av > peak) peak = av; }
  const rms = Math.sqrt(sum / src.length);
  audioStats.blocks++; audioStats.sentFrames += frames;
  if (rms > 1e-4) audioStats.nonSilentBlocks++;
  audioStats.maxBlockRms = Math.max(audioStats.maxBlockRms, rms); audioStats.maxPeak = Math.max(audioStats.maxPeak, peak);
  let out = src;
  if (a.rateRatio !== 1) out = resample(a, src, frames);
  a.destSent += out.length >> 1;
  a.node.port.postMessage({ t: 'b', d: out }, [out.buffer]);
}

// Linear interpolation from 48 kHz to the context's rate. Positions are in source frames; -1 is the last frame of the
// previous block, so each block stops before its own last frame and the next one carries on from there.
export function resample(a, src, frames) {
  const ratio = a.rateRatio;                      // source frames per output frame
  const out = new Float32Array((Math.ceil((frames + 1) / ratio) + 1) * 2);
  let pos = a.phase, n = 0;
  for (; pos < frames - 1; pos += ratio, n++) {
    const i = Math.floor(pos), f = pos - i;
    const l0 = i < 0 ? a.lastL : src[i * 2], r0 = i < 0 ? a.lastR : src[i * 2 + 1];
    out[n * 2] = l0 + (src[i * 2 + 2] - l0) * f;
    out[n * 2 + 1] = r0 + (src[i * 2 + 3] - r0) * f;
  }
  a.phase = pos - frames;
  a.lastL = src[(frames - 1) * 2]; a.lastR = src[(frames - 1) * 2 + 1];
  return out.slice(0, n * 2);
}

export function audioStop() {
  const a = audio; audio = null;
  if (!a) return;
  a.closed = true; clearInterval(a.timer);
  try { a.node && a.node.disconnect(); a.ctx.close(); } catch { /* already closed */ }
  audioStats.state = 'closed';
}

// ---------------------------------------------------------------------------------------------------------
// Files
// ---------------------------------------------------------------------------------------------------------

let picked = null;

/** Opens the browser's file chooser (an <input type=file>); resolves to the file name, or null when cancelled. */
export function pickFile(accept) {
  return new Promise((resolve) => {
    const input = document.createElement('input');
    input.type = 'file'; input.accept = accept; input.style.display = 'none';
    document.body.appendChild(input);
    const done = (value) => { input.remove(); resolve(value); };
    input.addEventListener('change', async () => {
      const file = input.files && input.files[0];
      if (!file) return done(null);
      picked = bytesToBase64(new Uint8Array(await file.arrayBuffer()));
      done(file.name);
    });
    input.addEventListener('cancel', () => done(null));
    input.click();
  });
}

/** The bytes of the file chosen by the last pickFile, as base64. */
export function pickedData() { const d = picked; picked = null; return d || ''; }

/** Starts a download of the given file (base64 bytes). */
export function download(name, base64, mime) {
  const blob = new Blob([base64ToBytes(base64)], { type: mime || 'application/octet-stream' });
  const url = URL.createObjectURL(blob);
  const a = document.createElement('a');
  a.href = url; a.download = name; a.style.display = 'none';
  document.body.appendChild(a); a.click();
  setTimeout(() => { a.remove(); URL.revokeObjectURL(url); }, 4000);
}

function bytesToBase64(bytes) {
  let s = '';
  for (let i = 0; i < bytes.length; i += 0x8000) s += String.fromCharCode.apply(null, bytes.subarray(i, i + 0x8000));
  return btoa(s);
}
function base64ToBytes(b64) {
  const s = atob(b64), bytes = new Uint8Array(s.length);
  for (let i = 0; i < s.length; i++) bytes[i] = s.charCodeAt(i);
  return bytes;
}

// ---------------------------------------------------------------------------------------------------------
// localStorage (throws in some private modes; the callers fall back to memory)
// ---------------------------------------------------------------------------------------------------------

export function storageGet(key) { try { return window.localStorage.getItem(key); } catch { return null; } }
export function storageSet(key, value) { try { window.localStorage.setItem(key, value); return true; } catch { return false; } }

// ---------------------------------------------------------------------------------------------------------
// The T-8 drive through the File System Access API (desktop Chrome and Edge)
// ---------------------------------------------------------------------------------------------------------

let driveHandle = null;

export function driveSupported() { return typeof window.showDirectoryPicker === 'function'; }

/** Lets the user pick the T-8 drive folder. Resolves to its name, or null when cancelled. */
export async function driveChoose() {
  try {
    driveHandle = await window.showDirectoryPicker({ id: 't8drive', mode: 'readwrite' });
  } catch (error) {
    if (error && error.name === 'AbortError') return null;
    throw error;
  }
  return driveHandle.name;
}

async function ensurePermission() {
  if (!driveHandle) throw new Error('No T-8 drive was chosen.');
  if (driveHandle.queryPermission && (await driveHandle.queryPermission({ mode: 'readwrite' })) !== 'granted') {
    if (!driveHandle.requestPermission || (await driveHandle.requestPermission({ mode: 'readwrite' })) !== 'granted')
      throw new Error('Permission to use the T-8 drive was not given.');
  }
}

async function subdir(parent, name) {
  for await (const [entryName, handle] of parent.entries()) {
    if (handle.kind === 'directory' && entryName.toUpperCase() === name.toUpperCase()) return handle;
  }
  return null;
}

async function walk(dir, prefix, out) {
  for await (const [name, handle] of dir.entries()) {
    if (handle.kind === 'directory') await walk(handle, prefix + name + '/', out);
    else if (name.toUpperCase().endsWith('.PRM')) {
      const file = await handle.getFile();
      out.push(prefix + name + '\t' + bytesToBase64(new Uint8Array(await file.arrayBuffer())));
    }
  }
}

/** Reads BACKUP/BASS and BACKUP/RHYTHM; returns "path<TAB>base64" lines, or '' when the folder has no BACKUP. */
export async function driveReadBackup() {
  await ensurePermission();
  const backup = await subdir(driveHandle, 'BACKUP');
  if (!backup) return '';
  const out = [];
  for (const part of ['BASS', 'RHYTHM']) {
    const dir = await subdir(backup, part);
    if (!dir) return '';
    await walk(dir, part + '/', out);
  }
  return out.join('\n');
}

/** Writes "path<TAB>base64" lines under the drive's RESTORE folder (created if needed). */
export async function driveWriteRestore(lines) {
  await ensurePermission();
  const restore = await driveHandle.getDirectoryHandle('RESTORE', { create: true });
  let count = 0;
  for (const line of lines.split('\n')) {
    if (!line) continue;
    const tab = line.indexOf('\t');
    const parts = line.slice(0, tab).split('/');
    let dir = restore;
    for (const part of parts.slice(0, -1)) dir = await dir.getDirectoryHandle(part, { create: true });
    const file = await dir.getFileHandle(parts[parts.length - 1], { create: true });
    const writable = await file.createWritable();
    await writable.write(base64ToBytes(line.slice(tab + 1)));
    await writable.close();
    count++;
  }
  return count;
}
