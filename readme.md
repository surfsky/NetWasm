# NetWasm 项目

这个项目演示了用 C# 生成 WASM 并运行在浏览器中，包含字符串处理功能和可视化演示界面。

![项目运行截图](./doc/netwasm.png)

## 🚀 快速开始

```bash
# 1. 克隆项目
git clone <repository-url>
cd NetWasm

# 2. 编译 WASM 版本
dotnet build -c Release -p:BuildForWasm=true

# 3. 启动演示服务器
python3 -m http.server 8080

# 4. 打开浏览器访问 http://localhost:8080
# 体验 C# WASM 字符串处理功能！
```

## 项目特性

- 支持斐波那契数列计算
- WASI 日期时间功能测试
- 性能计时测试
- 条件编译配置，支持控制台和 WASM 双目标
- **字符串辅助类**：提供常用字符串操作方法（反转、大小写转换、查找替换等）
- **浏览器 WASM 集成**：支持在浏览器中直接调用 C# 方法
- **HTML 演示界面**：可视化的字符串处理功能演示



## 编译

```bash
dotnet build -c Release   # 编译控制台版本
dotnet build -c Release -p:BuildForWasm=true  # 编译浏览器WASM版本
```


## 运行

### 控制台版本
```bash
dotnet run -c Release   # 运行控制台版本
```

### 浏览器 WASM 版本
```bash
# 1. 编译WASM版本
dotnet build -c Release -p:BuildForWasm=true

# 2. 启动HTTP服务器
python3 -m http.server 8080

# 3. 在浏览器中访问
# http://localhost:8080
```


## 依赖

- .NET 8.0 SDK
- Python 3（用于启动HTTP服务器）
- 现代浏览器（支持 WebAssembly）

## 文件结构

- `Program.cs` - 主程序入口
- `WasiDateTest.cs` - WASI 日期时间测试类
- `StringHelper.cs` - 字符串辅助类（支持JavaScript互操作）
- `StringHelperTest.cs` - 字符串辅助类测试方法
- `NetWasm.csproj` - 项目配置文件
- `index.html` - HTML演示界面
- `main.js` - WASM加载器
- `build-*.sh` - 编译脚本
- `doc/` - 文档和截图

## 字符串辅助类功能

`StringHelper` 类提供了以下字符串处理方法，支持在浏览器中通过 JavaScript 调用：

- `Reverse(string)` - 字符串反转
- `ToUpper(string)` / `ToLower(string)` - 大小写转换
- `Trim(string)` - 去除首尾空格
- `GetLength(string)` - 获取字符串长度
- `IsNullOrEmpty(string)` - 检查空值或null
- `Contains(string, substring)` - 检查是否包含子字符串
- `Replace(string, oldValue, newValue)` - 字符串替换
- `Substring(string, startIndex, length)` - 字符串截取
- `Join(string, separator)` - 字符串数组连接

## HTML 演示界面

项目包含一个完整的 HTML 演示界面 (`index.html`)，提供：

- 🔄 **字符串反转**：实时反转输入的字符串
- 📝 **大小写转换**：转换为大写或小写
- ✂️ **字符串处理**：去除空格、获取长度
- 🔍 **查找与替换**：检查包含关系、字符串替换
- 📋 **字符串连接**：使用自定义分隔符连接字符串

### 使用步骤

1. 编译 WASM 版本：`dotnet build -c Release -p:BuildForWasm=true`
2. 启动 HTTP 服务器：`python3 -m http.server 8080`
3. 打开浏览器访问：`http://localhost:8080`
4. 在网页中测试各种字符串处理功能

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

## 技术实现

### 浏览器 WASM 集成

项目使用 .NET 8 的 WebAssembly 支持，实现了 C# 代码在浏览器中的直接运行：

- **JavaScript 互操作**：使用 `[JSExport]` 特性标记 C# 方法，使其可被 JavaScript 调用
- **模块化加载**：通过 `dotnet.js` 加载器动态加载 WASM 模块
- **类型安全**：保持 C# 的强类型特性，同时提供 JavaScript 友好的接口
- **异步支持**：支持异步方法调用和 Promise 集成

### 编译配置

```xml
<!-- 浏览器 WASM 配置 -->
<PropertyGroup Condition="'$(BuildForWasm)' == 'true'">
  <RuntimeIdentifier>browser-wasm</RuntimeIdentifier>
  <UseAppHost>false</UseAppHost>
  <WasmGenerateRunV8Script>true</WasmGenerateRunV8Script>
  <WasmMainJSPath>main.js</WasmMainJSPath>
</PropertyGroup>
```

## 关于 WASI 和 WasmTime

WebAssembly System Interface（WASI）是一个为WebAssembly（Wasm）设计的标准API，旨在提供一种安全、可移植的方式来访问底层操作系统功能。以下是关于WASI的基础概念、优势、类型、应用场景以及常见问题及其解决方案的详细解答。WASI API 有以下接口：

- 文件系统操作：如读取、写入、创建文件和目录。
- 网络通信：如TCP/UDP套接字操作。
- 随机数生成：提供加密安全的随机数生成器。
- 时间获取：获取当前时间和日期。
- 环境变量和命令行参数：访问运行时的环境信息和参数。


WASMTime 是一个基于 WASI 的 WebAssembly 运行时，可运行支持 wasi 的 wasm。