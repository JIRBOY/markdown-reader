using System;
using System.IO;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using Markdig;
using HtmlAgilityPack;
using Microsoft.Win32;
using System.Collections.Generic;

namespace MarkdownReader
{
    public partial class MainWindow : Window
    {
        private double _currentFontSize = 16;
        private readonly double _minFontSize = 8;
        private readonly double _maxFontSize = 72;
        private string? _currentFilePath;
        private bool _isAutoScrolling = false;
        private System.Windows.Threading.DispatcherTimer? _autoScrollTimer;
        private Point _lastMousePosition;

        public MainWindow()
        {
            InitializeComponent();
            InitializeDocument();
            
            // 设置窗口标题
            this.Title = "Markdown Reader";
            
            // 初始化自动滚动定时器
            InitializeAutoScrollTimer();
            
            // 聚焦到窗口本身，确保键盘事件能被捕获
            this.Focus();
        }

        private void InitializeDocument()
        {
            var doc = new FlowDocument
            {
                FontFamily = new FontFamily("Segoe UI"),
                FontSize = _currentFontSize,
                Foreground = Brushes.White,
                Background = new SolidColorBrush(Color.FromRgb(30, 30, 30)),
                // 设置页面边距：左右 60 像素（约 2 个字符宽度），上下 40 像素
                PagePadding = new Thickness(60, 40, 60, 40),
                LineHeight = 1.6
            };
            DocumentViewer.Document = doc;
        }

        private void Window_KeyDown(object sender, KeyEventArgs e)
        {
            // 如果正在自动滚动，按任意键停止
            if (_isAutoScrolling && e.Key != Key.System)
            {
                StopAutoScroll();
                return;
            }

            // Ctrl+O: 打开文件
            if (e.Key == Key.O && Keyboard.Modifiers.HasFlag(ModifierKeys.Control))
            {
                MenuOpen_Click(null, null);
                e.Handled = true;
                return;
            }

            // Ctrl+W: 关闭窗口
            if (e.Key == Key.W && Keyboard.Modifiers.HasFlag(ModifierKeys.Control))
            {
                Close();
                e.Handled = true;
                return;
            }

            var scrollViewer = GetScrollViewer();
            if (scrollViewer == null) return;

            // 上箭头：向上滚动
            if (e.Key == Key.Up)
            {
                scrollViewer.ScrollToVerticalOffset(scrollViewer.VerticalOffset - 40);
                e.Handled = true;
                return;
            }

            // 下箭头：向下滚动
            if (e.Key == Key.Down)
            {
                scrollViewer.ScrollToVerticalOffset(scrollViewer.VerticalOffset + 40);
                e.Handled = true;
                return;
            }

            // Page Up：向上翻页
            if (e.Key == Key.PageUp)
            {
                scrollViewer.ScrollToVerticalOffset(scrollViewer.VerticalOffset - scrollViewer.ViewportHeight);
                e.Handled = true;
                return;
            }

            // Page Down：向下翻页
            if (e.Key == Key.PageDown)
            {
                scrollViewer.ScrollToVerticalOffset(scrollViewer.VerticalOffset + scrollViewer.ViewportHeight);
                e.Handled = true;
                return;
            }

            // Home：滚动到顶部
            if (e.Key == Key.Home)
            {
                scrollViewer.ScrollToTop();
                e.Handled = true;
                return;
            }

            // End：滚动到底部
            if (e.Key == Key.End)
            {
                scrollViewer.ScrollToBottom();
                e.Handled = true;
                return;
            }

            if (e.Key == Key.OemPlus || e.Key == Key.Add)
            {
                IncreaseFontSize();
                e.Handled = true;
            }
            else if (e.Key == Key.OemMinus || e.Key == Key.Subtract)
            {
                DecreaseFontSize();
                e.Handled = true;
            }
            else if (e.Key == Key.Escape)
            {
                if (_isAutoScrolling)
                {
                    StopAutoScroll();
                }
                else
                {
                    Close();
                }
                e.Handled = true;
            }
        }

        private void IncreaseFontSize()
        {
            if (_currentFontSize < _maxFontSize)
            {
                _currentFontSize = Math.Min(_currentFontSize + 2, _maxFontSize);
                UpdateFontSize();
            }
        }

        private void DecreaseFontSize()
        {
            if (_currentFontSize > _minFontSize)
            {
                _currentFontSize = Math.Max(_currentFontSize - 2, _minFontSize);
                UpdateFontSize();
            }
        }

        private void UpdateFontSize()
        {
            if (DocumentViewer.Document != null)
            {
                DocumentViewer.Document.FontSize = _currentFontSize;
                FontSizeText.Text = $"{_currentFontSize}px";
                StatusText.Text = $"字号：{_currentFontSize}px";
            }
        }

        private ScrollViewer? GetScrollViewer()
        {
            // FlowDocumentScrollViewer 的内部 ScrollViewer 需要通过 VisualTreeHelper 获取
            return FindVisualChild<ScrollViewer>(DocumentViewer);
        }

        private T? FindVisualChild<T>(DependencyObject parent) where T : DependencyObject
        {
            for (int i = 0; i < System.Windows.Media.VisualTreeHelper.GetChildrenCount(parent); i++)
            {
                var child = System.Windows.Media.VisualTreeHelper.GetChild(parent, i);
                if (child is T t)
                    return t;
                
                var grandChild = FindVisualChild<T>(child);
                if (grandChild != null)
                    return grandChild;
            }
            return null;
        }

        private void InitializeAutoScrollTimer()
        {
            _autoScrollTimer = new System.Windows.Threading.DispatcherTimer
            {
                Interval = TimeSpan.FromMilliseconds(50)
            };
            _autoScrollTimer.Tick += (s, e) =>
            {
                if (_isAutoScrolling)
                {
                    var scrollViewer = GetScrollViewer();
                    if (scrollViewer != null)
                    {
                        scrollViewer.ScrollToVerticalOffset(scrollViewer.VerticalOffset + 3);
                    }
                }
            };
        }

        private void StartAutoScroll()
        {
            _isAutoScrolling = true;
            _autoScrollTimer?.Start();
            var scrollViewer = GetScrollViewer();
            scrollViewer?.CaptureMouse();
            Cursor = Cursors.ScrollNS;
            StatusText.Text = "自动滚动中... 点击或按任意键停止";
        }

        private void StopAutoScroll()
        {
            _isAutoScrolling = false;
            _autoScrollTimer?.Stop();
            var scrollViewer = GetScrollViewer();
            scrollViewer?.ReleaseMouseCapture();
            Cursor = Cursors.Arrow;
            if (_currentFilePath != null)
            {
                StatusText.Text = $"已加载：{Path.GetFileName(_currentFilePath)}";
            }
            else
            {
                StatusText.Text = "就绪";
            }
        }

        private void MainScroll_MouseWheel(object sender, MouseWheelEventArgs e)
        {
            var scrollViewer = GetScrollViewer();
            if (scrollViewer == null) return;

            if (e.Delta > 0)
            {
                scrollViewer.ScrollToVerticalOffset(scrollViewer.VerticalOffset - 60);
            }
            else
            {
                scrollViewer.ScrollToVerticalOffset(scrollViewer.VerticalOffset + 60);
            }
            e.Handled = true;
        }

        private void MainScroll_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            if (_isAutoScrolling)
            {
                StopAutoScroll();
            }
            DocumentViewer.Focus();
        }

        private void MainScroll_MouseDown(object sender, MouseButtonEventArgs e)
        {
            // 鼠标中键点击：启动/停止自动滚动
            if (e.MiddleButton == MouseButtonState.Pressed)
            {
                if (_isAutoScrolling)
                {
                    StopAutoScroll();
                }
                else
                {
                    StartAutoScroll();
                    _lastMousePosition = e.GetPosition(DocumentViewer);
                }
                e.Handled = true;
            }
        }

        private void MainScroll_MouseMove(object sender, MouseEventArgs e)
        {
            if (_isAutoScrolling)
            {
                var scrollViewer = GetScrollViewer();
                if (scrollViewer == null) return;

                var currentPosition = e.GetPosition(DocumentViewer);
                var delta = _lastMousePosition.Y - currentPosition.Y;
                
                if (Math.Abs(delta) > 2)
                {
                    scrollViewer.ScrollToVerticalOffset(scrollViewer.VerticalOffset + delta);
                    _lastMousePosition = currentPosition;
                }
            }
        }

        private void MainScroll_MouseLeave(object sender, MouseEventArgs e)
        {
            if (_isAutoScrolling)
            {
                StopAutoScroll();
            }
        }

        public void LoadFile(string filePath)
        {
            try
            {
                if (!File.Exists(filePath))
                {
                    StatusText.Text = $"错误：文件不存在 - {filePath}";
                    MessageBox.Show($"文件不存在：\n{filePath}", "错误", MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }

                _currentFilePath = filePath;
                FileNameText.Text = Path.GetFileName(filePath);

                // 尝试多种编码读取文件
                string markdown;
                try
                {
                    // 优先使用 UTF-8
                    markdown = File.ReadAllText(filePath, System.Text.Encoding.UTF8);
                }
                catch
                {
                    // 如果 UTF-8 失败，尝试默认编码
                    markdown = File.ReadAllText(filePath);
                }

                if (string.IsNullOrEmpty(markdown))
                {
                    StatusText.Text = "警告：文件内容为空";
                    return;
                }

                RenderMarkdown(markdown);

                StatusText.Text = $"已加载：{Path.GetFileName(filePath)}";
            }
            catch (Exception ex)
            {
                StatusText.Text = $"错误：{ex.Message}";
                MessageBox.Show($"加载文件时出错：\n{ex.Message}\n\n文件路径：{filePath}", "错误", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void RenderMarkdown(string markdown)
        {
            try
            {
                // 使用 Markdig 解析 Markdown 为 HTML
                var pipeline = new MarkdownPipelineBuilder()
                    .UseAdvancedExtensions()
                    .UseMathematics()
                    .UseFigures()
                    .UseFootnotes()
                    .UseGridTables()
                    .Build();

                var html = Markdown.ToHtml(markdown, pipeline);
                
                // 调试：保存 HTML 到文件
                try
                {
                    File.WriteAllText("D:\\debug_html.txt", html);
                }
                catch { }

                // 将 HTML 转换为 FlowDocument
                var doc = HtmlToFlowDocument(html);
                DocumentViewer.Document = doc;

                // 应用当前字号
                UpdateFontSize();
                
                StatusText.Text = $"渲染成功：{markdown.Length} 字符";
            }
            catch (Exception ex)
            {
                StatusText.Text = $"渲染错误：{ex.Message}";
                MessageBox.Show($"渲染 Markdown 时出错：\n{ex.Message}\n\n{ex.StackTrace}", "渲染错误", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private FlowDocument HtmlToFlowDocument(string html)
        {
            var doc = new FlowDocument
            {
                FontFamily = new FontFamily("Segoe UI"),
                FontSize = _currentFontSize,
                Foreground = Brushes.White,
                Background = new SolidColorBrush(Color.FromRgb(30, 30, 30)),
                // 设置页面边距：左右 60 像素（约 2 个字符宽度），上下 40 像素
                PagePadding = new Thickness(60, 40, 60, 40),
                LineHeight = 1.6,
                TextAlignment = TextAlignment.Left
            };

            var htmlDoc = new HtmlDocument();
            htmlDoc.LoadHtml(html);

            // 处理 body 节点
            var body = htmlDoc.DocumentNode.SelectSingleNode("//body");
            if (body == null)
                body = htmlDoc.DocumentNode;

            // 遍历 body 的直接子节点
            foreach (var child in body.ChildNodes)
            {
                ProcessHtmlNodeToDocument(doc, child);
            }

            return doc;
        }

        private void ProcessHtmlNodeToDocument(FlowDocument doc, HtmlNode node)
        {
            if (node.NodeType == HtmlNodeType.Text)
            {
                // 忽略纯文本节点
                return;
            }

            // 处理表格 - 直接添加到文档
            if (node.Name?.ToLower() == "table")
            {
                var paragraph = new Paragraph();
                RenderTable(paragraph, node);
                doc.Blocks.Add(paragraph);
                return;
            }

            // 处理标题
            if (node.Name?.ToLower() == "h1" || node.Name?.ToLower() == "h2" || 
                node.Name?.ToLower() == "h3" || node.Name?.ToLower() == "h4")
            {
                var paragraph = new Paragraph();
                ProcessHtmlNode(node, paragraph);
                doc.Blocks.Add(paragraph);
                return;
            }

            // 处理段落
            if (node.Name?.ToLower() == "p")
            {
                var paragraph = new Paragraph();
                foreach (var child in node.ChildNodes)
                {
                    ProcessHtmlNode(child, paragraph);
                }
                doc.Blocks.Add(paragraph);
                return;
            }

            // 处理列表
            if (node.Name?.ToLower() == "ul" || node.Name?.ToLower() == "ol")
            {
                var paragraph = new Paragraph();
                ProcessHtmlNode(node, paragraph);
                doc.Blocks.Add(paragraph);
                return;
            }

            // 处理引用
            if (node.Name?.ToLower() == "blockquote")
            {
                var paragraph = new Paragraph();
                ProcessHtmlNode(node, paragraph);
                doc.Blocks.Add(paragraph);
                return;
            }

            // 处理代码块
            if (node.Name?.ToLower() == "pre")
            {
                var paragraph = new Paragraph();
                ProcessHtmlNode(node, paragraph);
                doc.Blocks.Add(paragraph);
                return;
            }

            // 处理水平线
            if (node.Name?.ToLower() == "hr")
            {
                var paragraph = new Paragraph();
                ProcessHtmlNode(node, paragraph);
                doc.Blocks.Add(paragraph);
                return;
            }

            // 处理 div 容器 - 递归检查子节点
            if (node.Name?.ToLower() == "div")
            {
                foreach (var child in node.ChildNodes)
                {
                    ProcessHtmlNodeToDocument(doc, child);
                }
                return;
            }

            // 默认处理：创建段落
            var defaultParagraph = new Paragraph();
            ProcessHtmlNode(node, defaultParagraph);
            if (defaultParagraph.Inlines.Count > 0)
            {
                doc.Blocks.Add(defaultParagraph);
            }
        }

        private void ProcessHtmlNode(HtmlNode node, Paragraph paragraph, bool isHeading = false)
        {
            // 如果是表格，直接渲染，不包裹在 paragraph 中
            if (node.Name?.ToLower() == "table")
            {
                RenderTable(paragraph, node);
                return;
            }

            if (node.NodeType == HtmlNodeType.Text)
            {
                var text = node.InnerText;
                if (!string.IsNullOrWhiteSpace(text) || text.Contains("\n"))
                {
                    paragraph.Inlines.Add(new Run(text));
                }
                return;
            }

            switch (node.Name.ToLower())
            {
                case "h1":
                    AddHeading(paragraph, node, 24, FontWeights.Bold);
                    break;
                case "h2":
                    AddHeading(paragraph, node, 20, FontWeights.Bold);
                    break;
                case "h3":
                    AddHeading(paragraph, node, 18, FontWeights.Bold);
                    break;
                case "h4":
                    AddHeading(paragraph, node, 16, FontWeights.SemiBold);
                    break;
                case "h5":
                    AddHeading(paragraph, node, 14, FontWeights.SemiBold);
                    break;
                case "h6":
                    AddHeading(paragraph, node, 12, FontWeights.SemiBold);
                    break;
                case "p":
                    foreach (var child in node.ChildNodes)
                    {
                        ProcessHtmlNode(child, paragraph);
                    }
                    paragraph.Inlines.Add(new LineBreak());
                    break;
                case "br":
                    paragraph.Inlines.Add(new LineBreak());
                    break;
                case "strong":
                case "b":
                    {
                        var run = new Run(node.InnerText);
                        run.FontWeight = FontWeights.Bold;
                        paragraph.Inlines.Add(run);
                    }
                    break;
                case "em":
                case "i":
                    {
                        var run = new Run(node.InnerText);
                        run.FontStyle = FontStyles.Italic;
                        paragraph.Inlines.Add(run);
                    }
                    break;
                case "u":
                    {
                        var run = new Run(node.InnerText);
                        run.TextDecorations = TextDecorations.Underline;
                        paragraph.Inlines.Add(run);
                    }
                    break;
                case "code":
                    {
                        var run = new Run(node.InnerText);
                        run.FontFamily = new FontFamily("Consolas");
                        run.Background = new SolidColorBrush(Color.FromRgb(45, 45, 45));
                        paragraph.Inlines.Add(run);
                    }
                    break;
                case "pre":
                    {
                        var code = node.InnerText.Trim();
                        var run = new Run(code);
                        run.FontFamily = new FontFamily("Consolas");
                        run.Background = new SolidColorBrush(Color.FromRgb(45, 45, 45));
                        paragraph.Inlines.Add(run);
                        paragraph.Inlines.Add(new LineBreak());
                        paragraph.Inlines.Add(new LineBreak());
                    }
                    break;
                case "a":
                    {
                        var href = node.GetAttributeValue("href", "");
                        var text = node.InnerText ?? "";
                        if (!string.IsNullOrEmpty(text))
                        {
                            var link = new Hyperlink(new Run(text));
                            link.NavigateUri = new Uri(href, UriKind.RelativeOrAbsolute);
                            link.RequestNavigate += (s, e) =>
                            {
                                try
                                {
                                    System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo
                                    {
                                        FileName = href,
                                        UseShellExecute = true
                                    });
                                }
                                catch { /* 链接打开失败 */ }
                            };
                            link.TextDecorations = TextDecorations.Underline;
                            link.Foreground = Brushes.LightBlue;
                            paragraph.Inlines.Add(link);
                        }
                    }
                    break;
                case "img":
                    {
                        var src = node.GetAttributeValue("src", "");
                        if (!string.IsNullOrEmpty(src))
                        {
                            try
                            {
                                var bitmap = new System.Windows.Media.Imaging.BitmapImage();
                                bitmap.BeginInit();
                                bitmap.UriSource = new Uri(src, UriKind.RelativeOrAbsolute);
                                bitmap.CacheOption = System.Windows.Media.Imaging.BitmapCacheOption.OnLoad;
                                bitmap.EndInit();
                                bitmap.Freeze(); // 冻结以跨线程访问
                                
                                var img = new System.Windows.Controls.Image
                                {
                                    Source = bitmap,
                                    MaxWidth = 600,
                                    Stretch = Stretch.Uniform
                                };
                                var inlineUI = new InlineUIContainer(img);
                                paragraph.Inlines.Add(inlineUI);
                                paragraph.Inlines.Add(new LineBreak());
                            }
                            catch { /* 图片加载失败 */ }
                        }
                    }
                    break;
                case "ul":
                case "ol":
                    int itemIndex = 0;
                    var listItems = node.SelectNodes("li");
                    if (listItems != null)
                    {
                        foreach (var li in listItems)
                        {
                            if (li == null) continue;
                            
                            itemIndex++;
                            if (node.Name == "ol")
                            {
                                paragraph.Inlines.Add(new Run($"{itemIndex}. "));
                            }
                            else
                            {
                                paragraph.Inlines.Add(new Run("• "));
                            }
                            foreach (var child in li.ChildNodes)
                            {
                                if (child != null)
                                {
                                    ProcessHtmlNode(child, paragraph);
                                }
                            }
                            paragraph.Inlines.Add(new LineBreak());
                        }
                    }
                    break;
                case "blockquote":
                    {
                        var quoteRun = new Run(node.InnerText.Trim());
                        quoteRun.FontStyle = FontStyles.Italic;
                        quoteRun.Foreground = new SolidColorBrush(Color.FromRgb(136, 136, 136));
                        paragraph.Inlines.Add(quoteRun);
                        paragraph.Inlines.Add(new LineBreak());
                    }
                    break;
                case "hr":
                    paragraph.Inlines.Add(new Run("───────────────────────────────────────"));
                    paragraph.Inlines.Add(new LineBreak());
                    break;
                case "table":
                    // 表格处理：格式化为美观的文本表格
                    RenderTable(paragraph, node);
                    break;
                default:
                    foreach (var child in node.ChildNodes)
                    {
                        ProcessHtmlNode(child, paragraph);
                    }
                    break;
            }
        }

        private void AddHeading(Paragraph paragraph, HtmlNode node, double size, FontWeight weight)
        {
            var run = new Run(node.InnerText.Trim());
            run.FontSize = size;
            run.FontWeight = weight;
            run.Foreground = new SolidColorBrush(Color.FromRgb(204, 204, 204));
            paragraph.Inlines.Add(run);
            paragraph.Inlines.Add(new LineBreak());
            paragraph.Inlines.Add(new LineBreak());
        }

        private void RenderTable(Paragraph paragraph, HtmlNode tableNode)
        {
            // 获取所有行（包括 thead 和 tbody 中的 tr）
            var rows = tableNode.SelectNodes(".//tr");
            if (rows == null || rows.Count == 0) return;

            // 收集所有单元格数据
            var tableData = new List<List<string>>();
            int maxColumns = 0;

            foreach (var row in rows)
            {
                if (row == null) continue;

                var cells = new List<string>();
                var tds = row.SelectNodes("td");
                var ths = row.SelectNodes("th");
                var cells_nodes = tds ?? ths;

                if (cells_nodes != null)
                {
                    foreach (var cell in cells_nodes)
                    {
                        if (cell != null)
                        {
                            cells.Add(cell.InnerText?.Trim() ?? "");
                        }
                    }
                }

                if (cells.Count > 0)
                {
                    tableData.Add(cells);
                    if (cells.Count > maxColumns)
                        maxColumns = cells.Count;
                }
            }

            if (tableData.Count == 0 || maxColumns == 0) return;

            // 计算每列的最大宽度
            var columnWidths = new int[maxColumns];
            for (int col = 0; col < maxColumns; col++)
            {
                columnWidths[col] = 4; // 最小宽度
                foreach (var row in tableData)
                {
                    if (col < row.Count)
                    {
                        int cellWidth = row[col].Length;
                        if (cellWidth > columnWidths[col])
                            columnWidths[col] = cellWidth;
                    }
                }
            }

            // 添加表格标题
            var tableTitle = new Run("📊 表格内容：");
            tableTitle.FontWeight = FontWeights.Bold;
            tableTitle.Foreground = new SolidColorBrush(Color.FromRgb(100, 180, 255));
            paragraph.Inlines.Add(tableTitle);
            paragraph.Inlines.Add(new LineBreak());
            paragraph.Inlines.Add(new LineBreak());

            // 渲染表格 - 使用等宽字体确保对齐
            var tableFontFamily = new FontFamily("Consolas, Courier New, monospace");
            
            for (int rowIdx = 0; rowIdx < tableData.Count; rowIdx++)
            {
                var row = tableData[rowIdx];
                
                // 行首竖线
                var leftBorder = new Run("│ ");
                leftBorder.FontFamily = tableFontFamily;
                paragraph.Inlines.Add(leftBorder);

                for (int col = 0; col < maxColumns; col++)
                {
                    string cellText = col < row.Count ? row[col] : "";
                    // 左对齐，填充空格
                    cellText = cellText.PadRight(columnWidths[col]);
                    
                    var cellRun = new Run(cellText);
                    cellRun.FontFamily = tableFontFamily;
                    paragraph.Inlines.Add(cellRun);

                    if (col < maxColumns - 1)
                    {
                        var separator = new Run(" │ ");
                        separator.FontFamily = tableFontFamily;
                        paragraph.Inlines.Add(separator);
                    }
                }

                var rightBorder = new Run(" │");
                rightBorder.FontFamily = tableFontFamily;
                paragraph.Inlines.Add(rightBorder);
                paragraph.Inlines.Add(new LineBreak());

                // 如果是表头，添加分隔线
                if (rowIdx == 0)
                {
                    var leftSep = new Run("├");
                    leftSep.FontFamily = tableFontFamily;
                    paragraph.Inlines.Add(leftSep);
                    
                    for (int col = 0; col < maxColumns; col++)
                    {
                        var lineRun = new Run("─".PadRight(columnWidths[col] + 2, '─'));
                        lineRun.FontFamily = tableFontFamily;
                        paragraph.Inlines.Add(lineRun);
                        
                        if (col < maxColumns - 1)
                        {
                            var crossSep = new Run("┼");
                            crossSep.FontFamily = tableFontFamily;
                            paragraph.Inlines.Add(crossSep);
                        }
                    }
                    
                    var rightSep = new Run("┤");
                    rightSep.FontFamily = tableFontFamily;
                    paragraph.Inlines.Add(rightSep);
                    paragraph.Inlines.Add(new LineBreak());
                }
            }

            paragraph.Inlines.Add(new LineBreak());
        }

        // 支持多窗口
        public static void OpenFileInNewWindow(string filePath)
        {
            var window = new MainWindow();
            window.LoadFile(filePath);
            window.Show();
        }

        // 右键菜单 - 打开文件
        private void MenuOpen_Click(object sender, RoutedEventArgs e)
        {
            var openFileDialog = new OpenFileDialog
            {
                Filter = "Markdown 文件 (*.md;*.markdown)|*.md;*.markdown|文本文件 (*.txt)|*.txt|所有文件 (*.*)|*.*",
                Title = "打开 Markdown 文件"
            };

            if (openFileDialog.ShowDialog() == true)
            {
                LoadFile(openFileDialog.FileName);
            }
        }

        // 右键菜单 - 放大
        private void MenuZoomIn_Click(object sender, RoutedEventArgs e)
        {
            IncreaseFontSize();
        }

        // 右键菜单 - 缩小
        private void MenuZoomOut_Click(object sender, RoutedEventArgs e)
        {
            DecreaseFontSize();
        }

        // 拖拽进入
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

        // 拖拽放下
        private void MainScroll_Drop(object sender, DragEventArgs e)
        {
            if (e.Data.GetDataPresent(DataFormats.FileDrop))
            {
                var files = (string[])e.Data.GetData(DataFormats.FileDrop);
                if (files.Length > 0)
                {
                    var filePath = files[0];
                    var ext = Path.GetExtension(filePath).ToLower();
                    
                    if (ext == ".md" || ext == ".markdown" || ext == ".txt")
                    {
                        LoadFile(filePath);
                        StatusText.Text = $"已加载：{Path.GetFileName(filePath)}";
                    }
                    else
                    {
                        StatusText.Text = $"不支持的文件格式：{ext}";
                    }
                }
            }
        }
    }
}
