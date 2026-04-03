# Markdown Reader

极简化 Markdown 阅读器 - 基于.NET 9.0 WPF

[![License: MIT](https://img.shields.io/badge/License-MIT-yellow.svg)](https://opensource.org/licenses/MIT)
[![.NET](https://img.shields.io/badge/.NET-9.0-blue.svg)](https://dotnet.microsoft.com/)

## 功能特点

- ✅ 极简设计，专注于阅读体验
- ✅ 支持字体缩放（`+`放大 / `-`缩小）
- ✅ 支持 Markdown 表格渲染
- ✅ 支持数学公式（LaTeX）
- ✅ 支持图片显示
- ✅ 支持文本选择（只读，不支持编辑）
- ✅ 支持多窗口同时打开多个 MD 文件
- ✅ 支持命令行参数启动
- ✅ 支持双击 MD 文件自动加载
- ✅ 最大化、最小化、关闭窗口
- ✅ 按 `Esc` 快速退出
- ✅ **v1.1.0 新增**：完整的 Markdown 渲染（标题/粗体/斜体/链接/代码块/列表/引用）
- ✅ **v1.1.0 新增**：超链接可点击打开浏览器
- ✅ **v1.1.0 新增**：快捷键 `Ctrl+O` 打开文件、`Ctrl+W` 关闭窗口
- ✅ **v1.2.0 新增**：鼠标滚轮翻页
- ✅ **v1.2.0 新增**：鼠标中键自动滚动（连续翻页）
- ✅ **v1.2.0 新增**：箭头键 ↑↓ 翻页
- ✅ **v1.2.0 新增**：Page Up / Page Down 整页翻页
- ✅ **v1.2.0 新增**：Home / End 快速跳转顶部/底部

## 系统要求

- .NET 8.0 SDK
- Windows 10/11

## 编译

```bash
cd D:\Personal\OpenClaw\projects\MarkdownReader
dotnet build -c Release
```

## 运行

### 方式 1：直接运行
```bash
dotnet run
```

### 方式 2：带参数运行
```bash
dotnet run -- "README.md"
```

### 方式 3：双击 MD 文件
（需要关联文件类型）

## 快捷键

| 快捷键 | 功能 |
|--------|------|
| `+` / `=` | 增大字号 |
| `-` | 减小字号 |
| `Esc` | 停止自动滚动 / 退出程序 |
| `Ctrl+O` | 打开文件 |
| `Ctrl+W` | 关闭窗口 |
| `↑` (上箭头) | 向上滚动 |
| `↓` (下箭头) | 向下滚动 |
| `Page Up` | 向上整页翻页 |
| `Page Down` | 向下整页翻页 |
| `Home` | 滚动到顶部 |
| `End` | 滚动到底部 |
| **鼠标中键点击** | 启动/停止自动滚动 |
| **鼠标滚轮** | 上下翻页 |

## 使用说明

1. **启动程序**
   - 直接运行：`dotnet run`
   - 带文件运行：`dotnet run -- file.md`

2. **字体缩放**
   - 按 `+` 键增大字号
   - 按 `-` 键减小字号
   - 范围：8px - 72px

3. **多文件阅读**
   - 每次双击 MD 文件会打开新窗口
   - 支持同时打开多个文件

4. **退出程序**
   - 按 `Esc` 键
   - 或点击窗口关闭按钮

## 文件关联（可选）

将 .md 文件关联到此程序：

```powershell
# 设置文件关联
$progId = "MarkdownReader"
$command = "D:\Personal\OpenClaw\projects\MarkdownReader\bin\Release\net8.0-windows\MarkdownReader.exe"

# 创建 ProgID
New-Item -Path "HKCU:\Software\Classes\$progId" -Force
Set-ItemProperty -Path "HKCU:\Software\Classes\$progId" -Name "(Default)" -Value "Markdown Document"

# 设置打开命令
New-Item -Path "HKCU:\Software\Classes\$progId\shell\open\command" -Force
Set-ItemProperty -Path "HKCU:\Software\Classes\$progId\shell\open\command" -Name "(Default)" -Value "`"$command`" `"%1`""

# 关联.md 文件
New-Item -Path "HKCU:\Software\Classes\.md" -Force
Set-ItemProperty -Path "HKCU:\Software\Classes\.md" -Name "(Default)" -Value $progId
```

## 技术栈

- **.NET 8.0** - 运行时
- **WPF** - UI 框架
- **Markdig** - Markdown 解析器
- **HtmlAgilityPack** - HTML 解析器

## 依赖项

```xml
<PackageReference Include="Markdig" Version="0.37.0" />
<PackageReference Include="HtmlAgilityPack" Version="1.11.61" />
```

## 许可证

MIT License

## 版本历史

### v1.2.9 (2026-04-03 10:00)
- ✅ 修复：表格显示为空白的问题
- ✅ 重构：HTML 节点处理逻辑
- ✅ 优化：表格作为独立块级元素处理
- ✅ 优化：每个 HTML 块创建独立段落

### v1.2.8 (2026-04-03 09:55)
- ✅ 修复：双击 MD 文件打开
- ✅ 修复：命令行参数传递文件路径
- ✅ 修复：启动时加载文件的时序问题
- ✅ 新增：文件不存在错误提示

### v1.2.7 (2026-04-03 09:52)
- ✅ 修复：Esc 键退出功能
- ✅ 删除：右键菜单"关于"选项
- ✅ 优化：窗口焦点设置

### v1.2.6 (2026-04-03 09:48)
- ✅ 修复：页面边距设置（左右 60 像素，上下 40 像素）
- ✅ 新增：表格渲染为格式化文本
- ✅ 新增：自动计算列宽，左对齐显示
- ✅ 新增：表头分隔线（使用─制表符）
- ✅ 新增：表格标题图标📊

### v1.2.5 (2026-04-03 09:45)
- ✅ 修复：表格处理空引用异常
- ✅ 修复：列表处理空引用异常
- ✅ 修复：链接处理空引用异常
- ✅ 修复：图片处理跨线程访问问题
- ✅ 优化：增强节点遍历空值检查

### v1.2.4 (2026-04-03 09:40)
- ✅ 新增：应用程序图标（蓝色背景 + 白色文档 + Markdown 符号#）
- ✅ 新增：窗口标题栏显示图标
- ✅ 新增：任务栏显示图标
- ✅ 配置：Assets/app-icon.png 和 Assets/app-icon.ico

### v1.2.2 (2026-04-03 09:32)
- ✅ 优化：增加左右边距（60 像素，约 2 个字符宽度）
- ✅ 优化：改善显示效果，内容不贴窗口边缘
- ✅ 设置：PagePadding = Thickness(60, 40, 60, 40)

### v1.2.1 (2026-04-03 09:28)
- ✅ 修复：改回 FlowDocumentScrollViewer（单页模式）
- ✅ 修复：文件打开后不显示的问题
- ✅ 新增：FindVisualChild 辅助方法获取内部 ScrollViewer
- ✅ 优化：所有滚动操作通过内部 ScrollViewer 执行

### v1.2.0 (2026-04-03 09:17)
- ✅ 修复：去掉内部滚动条，只保留外层滚动条
- ✅ 新增：鼠标滚轮翻页（每次 60 像素）
- ✅ 新增：鼠标中键自动滚动（按下滚轮进入连续滚动模式）
- ✅ 新增：自动滚动时移动鼠标控制速度和方向
- ✅ 新增：箭头键 ↑↓ 翻页（40 像素）
- ✅ 新增：Page Up / Page Down 整页翻页
- ✅ 新增：Home / End 快速跳转顶部/底部
- ✅ 新增：Esc 停止自动滚动或关闭窗口

### v1.1.0 (2026-04-03 09:10)
- ✅ 完整的 HTML 转 FlowDocument 支持（标题/粗体/斜体/链接/图片/列表/代码块/表格/引用）
- ✅ 超链接可点击打开浏览器
- ✅ 代码块语法（Consolas 字体 + 深色背景）
- ✅ 快捷键 `Ctrl+O` 打开文件
- ✅ 快捷键 `Ctrl+W` 关闭窗口

### v1.0.0 (2026-04-03)
- 初始版本
