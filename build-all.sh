#!/bin/bash
# 编译并运行所有版本

echo "=== 清理项目 ==="
rm -rf bin obj

echo "\n=== 编译控制台版本 ==="
dotnet build -c Release
echo "\n=== 运行控制台版本 ==="
dotnet run -c Release

echo "\n=== 编译WASM版本 ==="
dotnet build -c Release -p:BuildForWasm=true
echo "\n=== 运行WASM版本 ==="
wasmtime bin/Release/net8.0/wasi-wasm/NetWasm.wasm

echo "\n=== 所有版本测试完成 ==="