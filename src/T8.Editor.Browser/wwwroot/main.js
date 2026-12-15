// Starts the .NET WebAssembly runtime and hands it the page helpers (t8host.js).
import { dotnet } from './_framework/dotnet.js';
import * as host from './t8host.js';

const splash = document.getElementById('splash');
const splashText = document.getElementById('splash-text');
const out = document.getElementById('out');

function fail(message) {
  splash.classList.add('error');
  splashText.textContent = message;
  console.error(message);
}

// Remove the splash as soon as Avalonia has put its canvas in the page.
new MutationObserver((_, observer) => {
  if (out.querySelector('canvas')) {
    splash.remove();
    observer.disconnect();
    window.__t8Ready = true;
  }
}).observe(out, { childList: true, subtree: true });

try {
  const runtime = await dotnet
    .withDiagnosticTracing(false)
    .withConfig({ environmentVariables: { MONO_LOG_LEVEL: 'error' } })
    .create();
  runtime.setModuleImports('t8host', host);
  const config = runtime.getConfig();
  host.setExports(await runtime.getAssemblyExports(config.mainAssemblyName));
  await runtime.runMain(config.mainAssemblyName, []);
} catch (error) {
  fail('The editor could not start: ' + (error && error.message ? error.message : error));
}
