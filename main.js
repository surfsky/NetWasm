// Main JavaScript file for WASM loading
import { dotnet } from './_framework/dotnet.js'

const { setModuleImports, getAssemblyExports, getConfig } = await dotnet
    .withDiagnosticTracing(false)
    .withApplicationArgumentsFromQuery()
    .create();

const config = getConfig();
const exports = await getAssemblyExports(config.mainAssemblyName);
const { Program } = exports.NetWasm;

// Run the main program
await Program.Main();

// Export functions for HTML to use
window.wasmExports = exports.NetWasm.StringHelper;