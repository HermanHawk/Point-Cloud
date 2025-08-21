using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using System.Windows.Media.Media3D;
using HelixToolkit.Wpf;
using Microsoft.Win32;

namespace PointCloudViewer
{
    /// <summary>
    /// MainWindow.xaml 的交互逻辑
    /// </summary>
    public partial class MainWindow : Window
    {
        private List<Point3D> points = new List<Point3D>();
        private PointsVisual3D pointVisual = new PointsVisual3D();
        private LinesVisual3D coordinateSystem = new LinesVisual3D();
        private ModelVisual3D rulerVisual = new ModelVisual3D();
        private TextBlock coordinateText = new TextBlock();
        public MainWindow()
        {
            InitializeComponent();
            // 将点可视化对象添加到视口
            viewport.Children.Add(pointVisual);
            // 添加坐标系
            SetupCoordinateSystem();

            // 添加标尺
            SetupRuler();

            // 添加坐标显示文本
            SetupCoordinateText();
            pointSizeSlider.ValueChanged += (s, e) => UpdatePointCloud();
            // 添加鼠标点击事件
            viewport.MouseDown += Viewport_MouseDown;


        }

        private void SetupCoordinateSystem()
        {
            // 创建坐标系
            double axisLength = 50.0;
            var origin = new Point3D(0, 0, 0);
            var xAxisEnd = new Point3D(axisLength, 0, 0);
            var yAxisEnd = new Point3D(0, axisLength, 0);
            var zAxisEnd = new Point3D(0, 0, axisLength);

            // 添加坐标轴
            coordinateSystem.Points.Add(origin);
            coordinateSystem.Points.Add(xAxisEnd);
            coordinateSystem.Points.Add(origin);
            coordinateSystem.Points.Add(yAxisEnd);
            coordinateSystem.Points.Add(origin);
            coordinateSystem.Points.Add(zAxisEnd);

            // 设置颜色
            coordinateSystem.Color = Colors.Black;
            coordinateSystem.Thickness = 2;

            viewport.Children.Add(coordinateSystem);

            // 添加坐标轴标签
            AddAxisLabel("X", xAxisEnd, Colors.Red);
            AddAxisLabel("Y", yAxisEnd, Colors.Green);
            AddAxisLabel("Z", zAxisEnd, Colors.Blue);
        }

        private void AddAxisLabel(string text, Point3D position, Color color)
        {
            var label = new TextVisual3D
            {
                Text = text,
                Position = position,
                Foreground = new SolidColorBrush(color),
                FontWeight = FontWeights.Bold,
                Height = 0.5
            };

            viewport.Children.Add(label);
        }

        private void SetupRuler()
        {
            #region 
            //// 创建简单的标尺网格
            //var meshBuilder = new MeshBuilder();
            //double size = 10.0;
            //int divisions = 10;

            //// 创建XY平面网格
            //for (int i = 0; i <= divisions; i++)
            //{
            //    double value = -size + (2 * size * i) / divisions;

            //    // X方向线
            //    meshBuilder.AddLine(new Point3D(-size, value, 0), new Point3D(size, value, 0));

            //    // Y方向线
            //    meshBuilder.AddLine(new Point3D(value, -size, 0), new Point3D(value, size, 0));
            //}

            //var mesh = meshBuilder.ToMesh();
            //var model = new GeometryModel3D
            //{
            //    Geometry = mesh,
            //    Material = new DiffuseMaterial(new SolidColorBrush(Color.FromArgb(64, 128, 128, 128)))
            //};

            //rulerVisual.Content = model;
            //viewport.Children.Add(rulerVisual);





            //// 使用 LinesVisual3D 创建标尺网格
            //double size = 10.0;
            //int divisions = 10;
            //double step = 2 * size / divisions;

            //// 创建网格线
            //for (int i = 0; i <= divisions; i++)
            //{
            //    double value = -size + i * step;

            //    // X方向线 (平行于X轴，Y值变化)
            //    rulerVisual.Points.Add(new Point3D(-size, value, 0));
            //    rulerVisual.Points.Add(new Point3D(size, value, 0));

            //    // Y方向线 (平行于Y轴，X值变化)
            //    rulerVisual.Points.Add(new Point3D(value, -size, 0));
            //    rulerVisual.Points.Add(new Point3D(value, size, 0));
            //}

            //rulerVisual.Color = Color.FromArgb(64, 128, 128, 128);
            //rulerVisual.Thickness = 1;

            //viewport.Children.Add(rulerVisual);
            #endregion

            #region 1
            //// 创建三个平面的标尺网格
            //double size = 10.0;
            //int divisions = 10;
            //double step = 2 * size / divisions;

            //// XY平面网格
            //for (int i = 0; i <= divisions; i++)
            //{
            //    double value = -size + i * step;

            //    // X方向线 (平行于X轴，Y值变化)
            //    rulerVisual.Points.Add(new Point3D(-size, value, 0));
            //    rulerVisual.Points.Add(new Point3D(size, value, 0));

            //    // Y方向线 (平行于Y轴，X值变化)
            //    rulerVisual.Points.Add(new Point3D(value, -size, 0));
            //    rulerVisual.Points.Add(new Point3D(value, size, 0));
            //}

            //// XZ平面网格
            //for (int i = 0; i <= divisions; i++)
            //{
            //    double value = -size + i * step;

            //    // X方向线 (平行于X轴，Z值变化)
            //    rulerVisual.Points.Add(new Point3D(-size, 0, value));
            //    rulerVisual.Points.Add(new Point3D(size, 0, value));

            //    // Z方向线 (平行于Z轴，X值变化)
            //    rulerVisual.Points.Add(new Point3D(value, 0, -size));
            //    rulerVisual.Points.Add(new Point3D(value, 0, size));
            //}

            //// YZ平面网格
            //for (int i = 0; i <= divisions; i++)
            //{
            //    double value = -size + i * step;

            //    // Y方向线 (平行于Y轴，Z值变化)
            //    rulerVisual.Points.Add(new Point3D(0, -size, value));
            //    rulerVisual.Points.Add(new Point3D(0, size, value));

            //    // Z方向线 (平行于Z轴，Y值变化)
            //    rulerVisual.Points.Add(new Point3D(0, value, -size));
            //    rulerVisual.Points.Add(new Point3D(0, value, size));
            //}

            //rulerVisual.Color = Color.FromArgb(64, 128, 128, 128);
            //rulerVisual.Thickness = 1;

            //viewport.Children.Add(rulerVisual);
            #endregion

            #region 2
            //// 创建简化的标尺网格
            //double size = 10.0;
            //int divisions = 10;
            //double step = 2 * size / divisions;

            //// XY平面网格
            //for (int i = 0; i <= divisions; i++)
            //{
            //    double value = -size + i * step;

            //    // X方向线 (平行于X轴，Y值变化)
            //    rulerVisual.Points.Add(new Point3D(-size, value, 0));
            //    rulerVisual.Points.Add(new Point3D(size, value, 0));

            //    // Y方向线 (平行于Y轴，X值变化)
            //    rulerVisual.Points.Add(new Point3D(value, -size, 0));
            //    rulerVisual.Points.Add(new Point3D(value, size, 0));
            //}

            //// XZ平面网格 - 只添加主轴线
            //rulerVisual.Points.Add(new Point3D(-size, 0, 0));
            //rulerVisual.Points.Add(new Point3D(size, 0, 0));

            //rulerVisual.Points.Add(new Point3D(0, 0, -size));
            //rulerVisual.Points.Add(new Point3D(0, 0, size));

            //// YZ平面网格 - 只添加主轴线
            //rulerVisual.Points.Add(new Point3D(0, -size, 0));
            //rulerVisual.Points.Add(new Point3D(0, size, 0));

            //rulerVisual.Points.Add(new Point3D(0, 0, -size));
            //rulerVisual.Points.Add(new Point3D(0, 0, size));

            //rulerVisual.Color = Color.FromArgb(64, 128, 128, 128);
            //rulerVisual.Thickness = 1;

            //viewport.Children.Add(rulerVisual);
            #endregion

            #region 3
            // 使用HelixToolkit的GridLinesVisual3D创建专业标尺

            // 创建半透明灰色的画刷
            var gridBrush = new SolidColorBrush(Color.FromArgb(64, 128, 128, 128));
            //// XY平面网格
            //var xyGrid = new GridLinesVisual3D
            //{
            //    Width = 20,
            //    Length = 20,
            //    MinorDistance = 1,
            //    MajorDistance = 5,
            //    Thickness = 0.5,
            //    Fill = gridBrush,
            //    Center = new Point3D(0, 0, 0)
            //};
            //viewport.Children.Add(xyGrid);

            //// 添加坐标轴延长线作为简单的XZ和YZ平面指示
            //var axisLines = new LinesVisual3D();

            //// X轴延长线 (红色)
            //axisLines.Points.Add(new Point3D(-10, 0, 0));
            //axisLines.Points.Add(new Point3D(10, 0, 0));

            //// Y轴延长线 (绿色)
            //axisLines.Points.Add(new Point3D(0, -10, 0));
            //axisLines.Points.Add(new Point3D(0, 10, 0));

            //// Z轴延长线 (蓝色)
            //axisLines.Points.Add(new Point3D(0, 0, -10));
            //axisLines.Points.Add(new Point3D(0, 0, 10));

            //axisLines.Thickness = 1;
            //axisLines.Color = Colors.Black;

            //viewport.Children.Add(axisLines);

            // XZ平面网格
            var xzGrid = new GridLinesVisual3D
            {
                Width = 100,
                Length = 100,
                MinorDistance = 1,
                MajorDistance = 5,
                Thickness = 0.5,
                Fill = gridBrush,
                Center = new Point3D(0, 0, 0),
                Normal = new Vector3D(0, 1, 0) // 旋转到XZ平面
            };
            viewport.Children.Add(xzGrid);

            // 添加坐标轴延长线作为简单的XZ和YZ平面指示
            var axisLines = new LinesVisual3D();

            // X轴延长线 (红色)
            axisLines.Points.Add(new Point3D(-50, 0, 0));
            axisLines.Points.Add(new Point3D(50, 0, 0));

            // Y轴延长线 (绿色)
            axisLines.Points.Add(new Point3D(0, -50, 0));
            axisLines.Points.Add(new Point3D(0, 50, 0));

            // Z轴延长线 (蓝色)
            axisLines.Points.Add(new Point3D(0, 0, -50));
            axisLines.Points.Add(new Point3D(0, 0, 50));

            axisLines.Thickness = 1;
            axisLines.Color = Colors.Black;

            viewport.Children.Add(axisLines);

            //// YZ平面网格
            //var yzGrid = new GridLinesVisual3D
            //{
            //    Width = 20,
            //    Length = 20,
            //    MinorDistance = 1,
            //    MajorDistance = 5,
            //    Thickness = 0.5,
            //    Fill = gridBrush,
            //    Center = new Point3D(0, 0, 0),
            //    Normal = new Vector3D(1, 0, 0) // 旋转到YZ平面
            //};
            //viewport.Children.Add(yzGrid);
            #endregion
        }

        private void SetupCoordinateText()
        {
            coordinateText.Background = new SolidColorBrush(Color.FromArgb(128, 255, 255, 255));
            coordinateText.Padding = new Thickness(5);
            coordinateText.HorizontalAlignment = HorizontalAlignment.Left;
            coordinateText.VerticalAlignment = VerticalAlignment.Bottom;
            coordinateText.Margin = new Thickness(10);
            coordinateText.Text = "点击点云显示坐标";

            // 添加到视口的覆盖层
            overlayGrid.Children.Add(coordinateText);
        }

        private void Viewport_MouseDown(object sender, MouseButtonEventArgs e)
        {
            // 获取鼠标位置
            Point mousePos = e.GetPosition(viewport);

            // 寻找最近的点
            var hitResult = viewport.Viewport.FindNearestPoint(mousePos);

            if (hitResult != null)
            {
                Point3D? nearestPoint = FindNearestPoint(hitResult.Value);

                if (nearestPoint.HasValue)
                {
                    coordinateText.Text = $"X: {nearestPoint.Value.X:F3}\nY: {nearestPoint.Value.Y:F3}\nZ: {nearestPoint.Value.Z:F3}";
                }
            }
        }

        private Point3D? FindNearestPoint(Point3D referencePoint)
        {
            if (points.Count == 0) return null;

            Point3D nearestPoint = points[0];
            double minDistance = double.MaxValue;

            foreach (var point in points)
            {
                double distance = (point - referencePoint).LengthSquared;

                if (distance < minDistance)
                {
                    minDistance = distance;
                    nearestPoint = point;
                }
            }

            // 设置一个阈值，避免点击空白处也显示点
            double threshold = 1.0; // 根据需要调整
            if (Math.Sqrt(minDistance) > threshold) return null;

            return nearestPoint;
        }
        private void LoadPointCloud_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                // 示例数据 - 实际可以从文件或数据库加载
                double[] sampleData = new double[] { -26.468977, 11.850801, -1.4706762 };

                // 或者从文件加载
                OpenFileDialog openFileDialog = new OpenFileDialog
                {
                    Filter = "文本文件|*.txt|所有文件|*.*",
                    Title = "选择点云数据文件"
                };

                if (openFileDialog.ShowDialog() == true)
                {
                    string fileContent = System.IO.File.ReadAllText(openFileDialog.FileName);
                    ProcessPointCloudData(fileContent);
                }

                // 或者直接使用示例数据
                // ProcessPointCloudData(sampleData);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"加载点云时出错: {ex.Message}", "错误", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void ProcessPointCloudData(string data)
        {
            points.Clear();
            string[] parts = data.Split(new[] { ' ', ',', '\t', '\r', '\n', '[', ']' }, StringSplitOptions.RemoveEmptyEntries);

            if (parts.Length % 3 != 0)
            {
                MessageBox.Show("数据格式不正确，必须是3的倍数", "错误", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }
            for (int i = 0; i < parts.Length - 2; i += 3)
            {
                if (double.TryParse(parts[i], out double x) &&
                    double.TryParse(parts[i + 1], out double y) &&
                    double.TryParse(parts[i + 2], out double z))
                {
                    points.Add(new Point3D(x, y, z));
                }
            }

            UpdatePointCloud();
        }

        private void ProcessPointCloudData(double[] data)
        {
            points.Clear();

            if (data.Length % 3 != 0)
            {
                MessageBox.Show("数据格式不正确，必须是3的倍数", "错误", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }
            for (int i = 0; i < data.Length - 2; i += 3)
            {
                points.Add(new Point3D(data[i], data[i + 1], data[i + 2]));
            }

            UpdatePointCloud();
        }

        private void UpdatePointCloud()
        {
            pointCountText.Text = $"{points.Count:N0} 个点";

            if (points.Count == 0)
            {
                pointVisual.Points = null;
                return;
            }
            // 计算Y值范围用于颜色映射
            double minY = points.Min(p => p.Y);
            double maxY = points.Max(p => p.Y);
            double rangeY = maxY - minY;

            if (rangeY == 0) rangeY = 1; // 避免除以零
            // 创建点云几何
            pointVisual.Points = new Point3DCollection(points);
            pointVisual.Size = pointSizeSlider.Value;
            //pointVisual.Color = Colors.Blue;
            // 应用颜色映射
            ApplyColorMap(minY, rangeY);

            // 自动调整视图以显示所有点
            viewport.ZoomExtents();
        }
        private void ApplyColorMap(double minY, double rangeY)
        {
            // 创建一个新的PointsVisual3D来替换旧的，以便更新颜色
            viewport.Children.Remove(pointVisual);
            pointVisual = new PointsVisual3D();

            pointVisual.Points = new Point3DCollection(points);
            pointVisual.Size = pointSizeSlider.Value;

            // 计算平均Y值用于单色渲染
            double avgY = points.Average(p => p.Y);
            double normalizedY = (avgY - minY) / rangeY;

            // 使用基于Y值的颜色
            pointVisual.Color = GetColorFromGradient(normalizedY);

            viewport.Children.Add(pointVisual);
        }
        private Int32Collection CreateIndices(int count)
        {
            var indices = new Int32Collection(count);
            for (int i = 0; i < count; i++)
            {
                indices.Add(i);
            }
            return indices;
        }

        private void ClearPointCloud_Click(object sender, RoutedEventArgs e)
        {
            points.Clear();
            pointVisual.Points = null;
            pointCountText.Text = "0 个点";
            coordinateText.Text = "点击点云显示坐标";
        }

        private void UpdatePointCloudMore()
        {
            pointCountText.Text = $"{points.Count:N0} 个点";

            if (points.Count == 0)
            {
                pointVisual.Points = null;
                return;
            }

            // 使用Dispatcher异步更新UI，防止界面冻结
            Dispatcher.BeginInvoke(new Action(() =>
            {
                try
                {
                    // 对于大数据量，分批处理
                    if (points.Count > 100000)
                    {
                        RenderLargePointCloud();
                    }
                    else
                    {
                        RenderNormalPointCloud();
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"渲染点云时出错: {ex.Message}", "错误", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }), System.Windows.Threading.DispatcherPriority.Background);
        }

        private void RenderNormalPointCloud()
        {
            pointVisual.Points = new Point3DCollection(points);
            pointVisual.Size = pointSizeSlider.Value;
            pointVisual.Color = Colors.Blue;
        }

        private void RenderLargePointCloud()
        {
            // 对于大数据量，使用更高效的方法
            var meshBuilder = new MeshBuilder();

            // 随机采样部分点显示，保持性能
            int sampleStep = (int)Math.Max(1, points.Count / 50000);
            var sampledPoints = new List<Point3D>();

            for (int i = 0; i < points.Count; i += sampleStep)
            {
                sampledPoints.Add(points[i]);
            }

            pointVisual.Points = new Point3DCollection(sampledPoints);
            pointVisual.Size = pointSizeSlider.Value;
            pointVisual.Color = Colors.Blue;
        }

        // 添加颜色映射
        private void ApplyColorMap()
        {
            if (points.Count == 0) return;

            // 计算Y值范围
            double minY = points.Min(p => p.Y);
            double maxY = points.Max(p => p.Y);

            var colors = new Color[points.Count];
            for (int i = 0; i < points.Count; i++)
            {
                double normalizedY = (points[i].Y - minY) / (maxY - minY);
                colors[i] = GetColorFromGradient(normalizedY);
            }

            // 更新模型颜色
            // 注意: HelixToolkit的PointsVisual3D不支持单独着色每个点
            // 需要使用其他方法或自定义着色器
        }

        private Color GetColorFromGradient(double value)
        {
            // 确保值在0-1范围内
            value = Math.Max(0, Math.Min(1, value));
            if (value < 0.25) return Color.FromRgb(0, (byte)(value * 4 * 255), 255);
            if (value < 0.5) return Color.FromRgb(0, 255, (byte)((1 - (value - 0.25) * 4) * 255));
            if (value < 0.75) return Color.FromRgb((byte)((value - 0.5) * 4 * 255), 255, 0);
            return Color.FromRgb(255, (byte)((1 - (value - 0.75) * 4) * 255), 0);
        }
    }
}
