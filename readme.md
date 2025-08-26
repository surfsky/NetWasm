# NetWasm 项目

这个项目演示了用 c# 生成 wasm 并运行

## 项目特性

- 支持斐波那契数列计算
- WASI 日期时间功能测试
- 性能计时测试
- 条件编译配置，支持控制台和 WASM 双目标

## 编译

```bash
dotnet build -c Release   # 编译控制台版本
dotnet build -c Release -p:BuildForWasm=true  # 编译WASM版本
```


## 运行

```bash
dotnet run -c Release   # 运行控制台版本
wasmtime bin/Release/net8.0/wasi-wasm/NetWasm.wasm   # 运行WASM版本
```


## 依赖

- .NET 8.0 SDK
- wasmtime（用于运行 WASM 文件）

## 文件结构

- `Program.cs` - 主程序入口
- `WasiDateTest.cs` - WASI 日期时间测试类
- `NetWasm.csproj` - 项目配置文件
- `build-*.sh` - 编译脚本


## 测试结果对比

### WASM版本（使用wasmtime）

- 执行时间 ：39,318,000 Ticks
- 计算结果 ：17160773352933361367
- 运行命令 ： wasmtime bin/Release/net8.0/wasi-wasm/NetWasm.wasm

### 原生.NET版本

- 执行时间 ：38,262,000 Ticks
- 计算结果 ：17160773352933361367
- 运行命令 ： dotnet run -c Release

## 性能分析

- WASM版本比原生.NET版本慢约2.8%（39,318,000 vs 38,262,000 Ticks）
- 两个版本的计算结果完全一致，验证了WASM编译的正确性
- 性能差异相对较小，说明.NET到WASM的编译优化效果不错


## 关于 WASI 和 WasmTime

WebAssembly System Interface（WASI）是一个为WebAssembly（Wasm）设计的标准API，旨在提供一种安全、可移植的方式来访问底层操作系统功能。以下是关于WASI的基础概念、优势、类型、应用场景以及常见问题及其解决方案的详细解答。WASI API 有以下接口：

- 文件系统操作：如读取、写入、创建文件和目录。
- 网络通信：如TCP/UDP套接字操作。
- 随机数生成：提供加密安全的随机数生成器。
- 时间获取：获取当前时间和日期。
- 环境变量和命令行参数：访问运行时的环境信息和参数。


WASMTime 是一个基于 WASI 的 WebAssembly 运行时，可运行支持 wasi 的 wasm。