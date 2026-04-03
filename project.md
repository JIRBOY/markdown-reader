# Markdown Reader 项目需求文档

**创建时间：** 2026-04-03  
**版本：** v1.0.0  
**技术栈：** .NET 8.0 WPF  

---

## 📋 项目概述

开发一个极简化设计的 Markdown 阅读器，专注于阅读体验，支持字体缩放、表格、公式和图片的正确显示。

---

## 🎯 功能需求

### 1. 核心功能

#### 1.1 文件加载
- ✅ 支持命令行参数启动：`MarkdownReader.exe file.md`
- ✅ 支持双击 MD 文件自动加载（需文件关联）
- ✅ 支持右键菜单打开文件
- ✅ 支持拖拽 MD/TXT 文件到视图区打开

#### 1.2 文件支持格式
- ✅ `.md` - Markdown 文件
- ✅ `.markdown` - Markdown 文件
- ✅ `.txt` - 文本文件
- ❌ 不支持其他格式

#### 1.3 渲染功能
- ✅ Markdown 语法解析（使用 Markdig）
- ✅ 表格渲染
- ✅ 数学公式（LaTeX）
- ✅ 图片显示
- ✅ 代码块高亮（待实现）
- ✅ 目录导航（待实现）

#### 1.4 字体控制
- ✅ 按 `+` 键增加字号（每次 +2px）
- ✅ 按 `-` 键减小字号（每次 -2px）
- ✅ 字号范围：8px - 72px
- ✅ 右键菜单支持放大/缩小
- ✅ 状态栏显示当前字号

#### 1.5 窗口控制
- ✅ 最大化窗口
- ✅ 最小化窗口
- ✅ 关闭窗口
- ✅ 按 `Esc` 键退出

#### 1.6 多窗口支持
- ✅ 支持同时打开多个 MD 文件
- ✅ 每个文件独立窗口
- ✅ 窗口标题显示文件名

#### 1.7 文本交互
- ✅ 支持文本选择
- ✅ 支持复制文本
- ❌ 不支持文本编辑（只读）

---

## 🖱️ 交互设计

### 2.1 键盘快捷键

| 快捷键 | 功能 | 说明 |
|--------|------|------|
| `+` / `=` | 放大字号 | 增加 2px |
| `-` | 缩小字号 | 减少 2px |
| `Esc` | 退出程序 | 关闭当前窗口 |
| `Ctrl+O` | 打开文件 | 待实现 |
| `Ctrl+W` | 关闭窗口 | 待实现 |

### 2.2 右键菜单

```
┌─────────────────────┐
│ 📂 打开文件 (_O)    │  ← 弹出文件选择对话框
├─────────────────────┤
│ 🔍+ 放大字号 (+)    │  ← 增加字号
│ 🔍- 缩小字号 (-)    │  ← 减小字号
├─────────────────────┤
│ ℹ 关于              │  ← 显示程序信息
└─────────────────────┘
```

### 2.3 拖拽功能

**支持的操作：**
- 拖拽 `.md` 文件到视图区 → 自动打开
- 拖拽 `.markdown` 文件到视图区 → 自动打开
- 拖拽 `.txt` 文件到视图区 → 自动打开

**不支持的操作：**
- 拖拽其他格式文件 → 显示错误提示

**视觉效果：**
- 支持的文件：显示复制光标 ✅
- 不支持的文件：显示禁止光标 ❌

---

## 🎨 UI 设计

### 3.1 主题

**深色主题：**
- 背景色：`#1e1e1e`
- 工具栏：`#2d2d2d`
- 边框：`#3d3d3d`
- 文字：`#cccccc`（主要）、`#888888`（次要）、`#666666`（状态栏）

### 3.2 布局

```
┌─────────────────────────────────────────┐
│  Markdown Reader              16px      │  ← 标题栏（40px）
├─────────────────────────────────────────┤
│                                         │
│                                         │
│            FlowDocument                 │  ← 主内容区
│            (Markdown 渲染)               │
│                                         │
│                                         │
├─────────────────────────────────────────┤
│  就绪              + 放大 | - 缩小 | Esc│  ← 状态栏（25px）
└─────────────────────────────────────────┘
```

### 3.3 字体

- **默认字体：** Segoe UI
- **默认字号：** 16px
- **行高：** 1.6
- **代码字体：** Consolas（待实现）

---

## 📦 技术实现

### 4.1 项目结构

```
MarkdownReader/
├── MarkdownReader.csproj    # 项目文件
├── App.xaml                 # 应用程序入口
├── App.xaml.cs              # 应用程序逻辑
├── MainWindow.xaml          # 主窗口 UI
├── MainWindow.xaml.cs       # 主窗口逻辑
├── README.md                # 使用说明
├── project.md               # 项目需求文档（本文件）
└── bin/
    └── Release/
        └── net8.0-windows/
            ├── MarkdownReader.exe
            ├── MarkdownReader.dll
            └── [依赖库]
```

### 4.2 依赖项

```xml
<PackageReference Include="Markdig" Version="0.37.0" />
<PackageReference Include="HtmlAgilityPack" Version="1.11.61" />
```

### 4.3 核心代码

#### 4.3.1 Markdown 解析
```csharp
var pipeline = new MarkdownPipelineBuilder()
    .UseAdvancedExtensions()
    .UseMathematics()
    .UseFigures()
    .UseFootnotes()
    .UseGridTables()
    .Build();

var html = Markdown.ToHtml(markdown, pipeline);
```

#### 4.3.2 字体缩放
```csharp
private void IncreaseFontSize()
{
    if (_currentFontSize < _maxFontSize)
    {
        _currentFontSize = Math.Min(_currentFontSize + 2, _maxFontSize);
        UpdateFontSize();
    }
}
```

#### 4.3.3 拖拽处理
```csharp
private void MainScroll_DragOver(object sender, DragEventArgs e)
{
    if (e.Data.GetDataPresent(DataFormats.FileDrop))
    {
        var files = (string[])e.Data.GetData(DataFormats.FileDrop);
        if (files.Length > 0)
        {
            var ext = Path.GetExtension(files[0]).ToLower();
            if (ext == ".md" || ext == ".markdown" || ext == ".txt")
            {
                e.Effects = DragDropEffects.Copy;
                return;
            }
        }
    }
    e.Effects = DragDropEffects.None;
    e.Handled = true;
}
```

---

## 🚀 编译和运行

### 5.1 编译

```bash
cd D:\Personal\OpenClaw\projects\MarkdownReader
dotnet build -c Release
```

### 5.2 运行

```bash
# 直接运行
dotnet run

# 带文件运行
dotnet run -- "README.md"

# 运行编译后的程序
.\bin\Release\net8.0-windows\MarkdownReader.exe "README.md"
```

### 5.3 文件关联（可选）

```powershell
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

---

## 📝 待实现功能

### 6.1 高优先级

- [ ] **代码块语法高亮** - 使用 Highlight.js 或类似库
- [ ] **目录导航** - 提取标题生成目录树
- [ ] **文件历史记录** - 记录最近打开的文件
- [ ] **搜索功能** - 在文档中搜索文本
- [ ] **打印支持** - 打印 Markdown 文档
- [x] **HTML 完整渲染** - ✅ v1.1.0 已实现（标题/粗体/斜体/链接/图片/列表/代码块/表格）
- [x] **快捷键 Ctrl+O** - ✅ v1.1.0 已实现
- [x] **快捷键 Ctrl+W** - ✅ v1.1.0 已实现

### 6.2 中优先级

- [ ] **主题切换** - 深色/浅色主题切换
- [ ] **字体选择** - 支持选择不同字体
- [ ] **图片缩放** - 点击图片放大查看
- [ ] **链接点击** - 点击链接打开浏览器
- [ ] **自动刷新** - 文件变化时自动刷新

### 6.3 低优先级

- [ ] **导出功能** - 导出为 PDF/HTML
- [ ] **批注功能** - 添加书签和批注
- [ ] **分屏阅读** - 左右分屏对比
- [ ] **全屏模式** - 无边框全屏阅读
- [ ] **插件系统** - 支持扩展插件

---

## 🐛 已知问题

### 7.1 当前版本问题

- [ ] HTML 到 FlowDocument 转换不够完善
- [ ] 复杂表格渲染可能有问题
- [ ] 数学公式渲染需要优化
- [ ] 大文件加载可能较慢

### 7.2 性能优化

- [ ] 大文件分页加载
- [ ] 图片懒加载
- [ ] 异步文件加载
- [ ] 缓存机制

---

## 📊 版本历史

### v1.1.0 (2026-04-03 09:10)

**新增功能：**
- ✅ 完整的 HTML 转 FlowDocument 支持（标题/粗体/斜体/链接/图片/列表/代码块/表格/引用）
- ✅ 超链接可点击打开浏览器
- ✅ 图片渲染支持
- ✅ 代码块语法（Consolas 字体 + 深色背景）
- ✅ 快捷键 `Ctrl+O` 打开文件
- ✅ 快捷键 `Ctrl+W` 关闭窗口

**改进：**
- 标题层级清晰（h1-h6 不同字号和字重）
- 列表支持（有序/无序）
- 引用块样式优化（斜体 + 灰色）
- 表格简化渲染（文本格式）

### v1.0.0 (2026-04-03)

**新增功能：**
- ✅ 基本 Markdown 渲染
- ✅ 字体缩放（+/- 键）
- ✅ 右键菜单
- ✅ 拖拽打开文件
- ✅ 多窗口支持
- ✅ 命令行参数支持
- ✅ 深色主题

**技术栈：**
- .NET 8.0 WPF
- Markdig 0.37.0
- HtmlAgilityPack 1.11.61

---

## 📞 维护说明

### 8.1 修改建议

1. **修改 UI 布局** - 编辑 `MainWindow.xaml`
2. **修改功能逻辑** - 编辑 `MainWindow.xaml.cs`
3. **修改依赖项** - 编辑 `MarkdownReader.csproj`
4. **修改主题颜色** - 在 `MainWindow.xaml` 中调整颜色值

### 8.2 编译注意事项

- .NET 8.0 SDK 会自动生成 `AssemblyInfo.cs`，不要手动创建
- 使用 `dotnet build -c Release` 编译 Release 版本
- 依赖库会自动下载到 `obj` 目录

### 8.3 测试建议

- 测试大文件加载性能
- 测试各种 Markdown 语法渲染
- 测试拖拽不同文件格式
- 测试多窗口同时打开

---

## 📄 许可证

MIT License

---

## 👥 贡献者

- OpenClaw Community

---

## 📝 更新日志

### v1.2.9 (2026-04-03 10:00)

**表格显示修复：**
- ✅ 重构 HtmlToFlowDocument：添加 ProcessHtmlNodeToDocument 方法
- ✅ 修复表格处理：表格作为独立块级元素处理
- ✅ 修复段落处理：每个 HTML 块级元素创建独立段落
- ✅ 支持 h1-h4、p、ul/ol、blockquote、pre、hr、table
- ✅ 表格不再被包裹在段落中，正常显示

### v1.2.10 (2026-04-03 10:08)

**编码检测修复：**
- ✅ 简化 ReadFileWithEncodingDetection 方法
- ✅ 支持 UTF-8 编码检测
- ✅ 支持 GBK/GB2312 编码（中文 Windows 默认）
- ✅ 添加 System.Text.Encoding.CodePages 包

### v1.2.11 (2026-04-03 10:45)

**框架升级和代码清理：**
- ✅ 升级到 .NET 9.0-windows（从 net8.0）
- ✅ 删除 Program.cs（使用 WPF 隐式入口点）
- ✅ 删除 TestWindow.xaml 测试文件
- ✅ 恢复 MainWindow 完整构造函数
- ✅ 版本更新为 1.2.11

**已知问题：**
- ⚠️ 窗口句柄为 0（可能是沙盒环境无头模式限制）
- ⚠️ 程序进程可以启动，但窗口无法显示
- ⚠️ 需要在真实 Windows 桌面环境中测试

### v1.2.8 (2026-04-03 09:55)

**文件关联和参数传递修复：**
- ✅ 修复 App.xaml：删除 StartupUri，改用 Startup 事件
- ✅ 修复 App.xaml.cs：在 Startup 事件中手动创建窗口
- ✅ 修复参数传递：使用 window.Loaded 事件延迟加载文件
- ✅ 支持双击 MD 文件打开
- ✅ 支持命令行参数传递文件路径
- ✅ 添加文件不存在错误提示

### v1.2.7 (2026-04-03 09:52)

**Esc 键和菜单优化：**
- ✅ 修复 Esc 键：添加 Window Focusable="True"
- ✅ 修复 Esc 键：构造函数中调用 this.Focus()
- ✅ 删除右键菜单"关于"选项
- ✅ 删除 MenuAbout_Click 方法

### v1.2.6 (2026-04-03 09:48)

**边距和表格渲染修复：**
- ✅ 修复边距问题：HtmlToFlowDocument 中设置 PagePadding = Thickness(60, 40, 60, 40)
- ✅ 新增表格渲染方法 RenderTable()
- ✅ 表格显示为格式化文本（使用 │ ─ ├ ┼ ┤ 等制表符）
- ✅ 自动计算列宽，左对齐
- ✅ 表头添加分隔线
- ✅ 表格标题显示📊图标

### v1.2.5 (2026-04-03 09:45)

**空引用异常修复：**
- ✅ 修复表格处理：添加 SelectNodes 空值检查
- ✅ 修复列表处理：添加 li 节点空值检查
- ✅ 修复链接处理：添加 InnerText 空值检查
- ✅ 修复图片处理：使用 BitmapImage.Freeze() 支持跨线程访问
- ✅ 增强默认分支：添加 child 节点空值检查

### v1.2.4 (2026-04-03 09:40)

**图标配置：**
- ✅ 创建应用程序图标（蓝色背景 + 白色文档 + Markdown 符号#）
- ✅ 配置 MainWindow.xaml Icon 属性
- ✅ 添加 Assets/app-icon.png 和 Assets/app-icon.ico
- ✅ 配置 MarkdownReader.csproj ApplicationIcon

### v1.2.3 (2026-04-03 09:35)

**兼容性修复：**
- ✅ 增强文件加载错误处理
- ✅ 支持多种编码自动检测（UTF-8 优先，失败则尝试默认编码）
- ✅ 添加详细错误提示对话框
- ✅ 显示渲染成功信息（字符数统计）
- ✅ 支持中文路径（如"D:\新建文件夹\xxx.md"）

### v1.2.2 (2026-04-03 09:32)

**优化体验：**
- ✅ 增加左右边距（60 像素，约 2 个字符宽度）
- ✅ 改善显示效果，内容不贴边
- ✅ 设置 PagePadding = Thickness(60, 40, 60, 40)

### v1.2.1 (2026-04-03 09:28)

**修复问题：**
- ✅ 改回 FlowDocumentScrollViewer（单页模式，只有一个滚动条）
- ✅ 修复文件不显示问题（通过 VisualTreeHelper 获取内部 ScrollViewer）
- ✅ 添加 FindVisualChild 辅助方法

**技术细节：**
- FlowDocumentScrollViewer 的滚动功能在内部 ScrollViewer 中
- 使用 VisualTreeHelper 遍历可视化树获取 ScrollViewer
- 所有滚动操作通过获取的 ScrollViewer 执行

### v1.2.0 (2026-04-03 09:17)

**修复问题：**
- ✅ 去掉内部滚动条，只保留外层 ScrollViewer
- ✅ 替换 FlowDocumentScrollViewer 为 FlowDocumentReader（ViewingMode="Scroll"）

**新增功能：**
- ✅ 鼠标滚轮翻页（每次 60 像素）
- ✅ 鼠标中键自动滚动（按下滚轮进入连续滚动模式）
- ✅ 自动滚动时移动鼠标可控制滚动速度和方向
- ✅ 点击鼠标左键或按任意键停止自动滚动
- ✅ 上箭头 ↑ - 向上滚动（40 像素）
- ✅ 下箭头 ↓ - 向下滚动（40 像素）
- ✅ Page Up - 向上整页翻页
- ✅ Page Down - 向下整页翻页
- ✅ Home - 滚动到顶部
- ✅ End - 滚动到底部
- ✅ Esc - 停止自动滚动（如果正在滚动）或关闭窗口

**技术细节：**
- 添加 DispatcherTimer 实现自动滚动
- 鼠标中键点击切换自动滚动状态
- 自动滚动时鼠标垂直移动控制滚动速度
- 所有键盘事件优先聚焦到 MainScroll

### v1.1.0 (2026-04-03 09:10)

**新增功能：**
- ✅ 完整的 HTML 转 FlowDocument 支持
  - 标题（h1-h6）
  - 粗体/斜体/下划线
  - 代码块（行内和块级）
  - 超链接（可点击打开浏览器）
  - 图片显示
  - 无序/有序列表
  - 引用块
  - 水平分割线
  - 表格（简化文本格式）
- ✅ 快捷键 `Ctrl+O` - 打开文件
- ✅ 快捷键 `Ctrl+W` - 关闭窗口

**改进：**
- 链接点击可自动打开默认浏览器
- 代码块使用 Consolas 字体 + 深色背景
- 标题使用不同字号和字重区分层级

**技术细节：**
- `ProcessHtmlNode` 方法重构，支持 20+ HTML 标签
- 添加 `AddHeading` 辅助方法处理标题

---

**最后更新：** 2026-04-03 09:10
