using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Shapes;
using PipeCalcul.Models;

namespace PipeCalcul.Views
{
    /// <summary>
    /// FlangeDetailWindow.xaml 的交互逻辑
    /// </summary>
    public partial class FlangeDetailWindow : Window
    {
        private ViewModels.FlangeDetailViewModel? _viewModel;

        public FlangeDetailWindow()
        {
            InitializeComponent();
            _viewModel = new ViewModels.FlangeDetailViewModel();
            this.DataContext = _viewModel;

            // 监听法兰数据变化，重绘图形
            _viewModel.PropertyChanged += (s, e) =>
            {
                if (e.PropertyName == nameof(ViewModels.FlangeDetailViewModel.Flange))
                {
                    DrawFlange3D();
                }
            };
        }

        /// <summary>
        /// 绘制法兰剖面示意图
        /// </summary>
        private void DrawFlange3D()
        {
            FlangeCanvas.Children.Clear();

            if (_viewModel?.Flange == null)
                return;

            var flange = _viewModel.Flange;

            // 计算缩放比例
            double maxDimension = flange.OutsideDiameter;
            double scale = Math.Min(280 / maxDimension, 2.0);

            double centerX = 200;
            double centerY = 180;

            // 绘制背景
            DrawBackground();

            // 绘制法兰剖面
            DrawFlangeSection(centerX, centerY, flange, scale);

            // 绘制尺寸标注
            DrawSectionDimensions(centerX, centerY, flange, scale);
        }

        /// <summary>
        /// 绘制背景
        /// </summary>
        private void DrawBackground()
        {
            // 绘制网格背景
            for (int i = 0; i <= 400; i += 20)
            {
                var line = new Line
                {
                    X1 = i, Y1 = 0,
                    X2 = i, Y2 = 350,
                    Stroke = new SolidColorBrush(Color.FromRgb(245, 245, 250)),
                    StrokeThickness = 1
                };
                FlangeCanvas.Children.Add(line);
            }

            for (int i = 0; i <= 350; i += 20)
            {
                var line = new Line
                {
                    X1 = 0, Y1 = i,
                    X2 = 400, Y2 = i,
                    Stroke = new SolidColorBrush(Color.FromRgb(245, 245, 250)),
                    StrokeThickness = 1
                };
                FlangeCanvas.Children.Add(line);
            }
        }

        /// <summary>
        /// 绘制法兰剖面
        /// </summary>
        private void DrawFlangeSection(double centerX, double centerY, Models.Flange flange, double scale)
        {
            double outerRadius = (flange.OutsideDiameter * scale) / 2;
            double innerRadius = (flange.InsideDiameterSeriesA * scale) / 2;
            double boltCenterRadius = (flange.BoltCircleDiameter * scale) / 2;
            double boltHoleRadius = (flange.BoltHoleDiameter * scale) / 2;
            double thickness = flange.FlangeHeight * scale;
            double sealingRadius = (flange.SealingFaceDiameter * scale) / 2;

            // 绘制剖面主体
            DrawFlangeSectionBody(centerX, centerY, outerRadius, innerRadius, thickness, sealingRadius);

            // 绘制螺栓孔剖面
            DrawBoltHolesSection(centerX, centerY, boltCenterRadius, boltHoleRadius, thickness, flange.BoltCount);

            // 绘制剖面纹理（金属材料纹理）
            DrawSectionTexture(centerX, centerY, outerRadius, thickness);

            // 绘制剖面标线
            DrawSectionLines(centerX, centerY, outerRadius, innerRadius, thickness);
        }

        /// <summary>
        /// 绘制法兰剖面主体
        /// </summary>
        private void DrawFlangeSectionBody(double centerX, double centerY, double outerRadius, double innerRadius, double thickness, double sealingRadius)
        {
            // 剖面高度的一半（垂直方向）
            double halfHeight = outerRadius * 0.6;

            // 法兰主体剖面（右半部分）
            var flangeBody = new Path
            {
                Stroke = new SolidColorBrush(Color.FromRgb(60, 60, 60)),
                StrokeThickness = 2,
                Fill = CreateMetalGradientBody()
            };

            var bodyGeometry = new PathGeometry();
            var figure = new PathFigure
            {
                StartPoint = new Point(centerX, centerY - halfHeight)
            };

            // 外轮廓（上边缘）
            figure.Segments.Add(new LineSegment(new Point(centerX + outerRadius, centerY - halfHeight), false));

            // 外轮廓（右侧边缘）
            figure.Segments.Add(new LineSegment(new Point(centerX + outerRadius, centerY + halfHeight), false));

            // 内轮廓（下边缘）
            figure.Segments.Add(new LineSegment(new Point(centerX + innerRadius, centerY + halfHeight), false));

            // 法兰厚度（内壁）
            figure.Segments.Add(new LineSegment(new Point(centerX + innerRadius, centerY - halfHeight), false));

            figure.IsClosed = true;
            bodyGeometry.Figures.Add(figure);
            flangeBody.Data = bodyGeometry;
            FlangeCanvas.Children.Add(flangeBody);

            // 法兰左半部分剖面
            var flangeBodyLeft = new Path
            {
                Stroke = new SolidColorBrush(Color.FromRgb(60, 60, 60)),
                StrokeThickness = 2,
                Fill = CreateMetalGradientBody()
            };

            var bodyGeometryLeft = new PathGeometry();
            var figureLeft = new PathFigure
            {
                StartPoint = new Point(centerX, centerY - halfHeight)
            };

            // 外轮廓（上边缘）
            figureLeft.Segments.Add(new LineSegment(new Point(centerX - outerRadius, centerY - halfHeight), false));

            // 外轮廓（左侧边缘）
            figureLeft.Segments.Add(new LineSegment(new Point(centerX - outerRadius, centerY + halfHeight), false));

            // 内轮廓（下边缘）
            figureLeft.Segments.Add(new LineSegment(new Point(centerX - innerRadius, centerY + halfHeight), false));

            // 法兰厚度（内壁）
            figureLeft.Segments.Add(new LineSegment(new Point(centerX - innerRadius, centerY - halfHeight), false));

            figureLeft.IsClosed = true;
            bodyGeometryLeft.Figures.Add(figureLeft);
            flangeBodyLeft.Data = bodyGeometryLeft;
            FlangeCanvas.Children.Add(flangeBodyLeft);

            // 密封面（橙色剖面）
            if (sealingRadius > innerRadius)
            {
                DrawSealingFaceSection(centerX, centerY, innerRadius, sealingRadius, halfHeight);
            }

            // 绘制中心对称线
            var centerLine = new Line
            {
                X1 = centerX,
                Y1 = centerY - outerRadius - 20,
                X2 = centerX,
                Y2 = centerY + outerRadius + 20,
                Stroke = new SolidColorBrush(Color.FromRgb(180, 50, 50)),
                StrokeThickness = 1.5,
                StrokeDashArray = new DoubleCollection { 10, 5 }
            };
            FlangeCanvas.Children.Add(centerLine);
        }

        /// <summary>
        /// 绘制密封面剖面
        /// </summary>
        private void DrawSealingFaceSection(double centerX, double centerY, double innerRadius, double sealingRadius, double halfHeight)
        {
            // 密封面突出部分（右侧）
            var sealingFaceRight = new Path
            {
                Stroke = new SolidColorBrush(Color.FromRgb(200, 100, 0)),
                StrokeThickness = 2,
                Fill = new SolidColorBrush(Color.FromRgb(255, 180, 100))
            };

            var sealingGeometry = new PathGeometry();
            var sealingFigure = new PathFigure
            {
                StartPoint = new Point(centerX + innerRadius, centerY - halfHeight)
            };

            // 密封面上表面
            sealingFigure.Segments.Add(new LineSegment(new Point(centerX + sealingRadius, centerY - halfHeight), false));

            // 密封面侧壁
            sealingFigure.Segments.Add(new LineSegment(new Point(centerX + sealingRadius, centerY + halfHeight), false));

            // 密封面上表面（返回）
            sealingFigure.Segments.Add(new LineSegment(new Point(centerX + innerRadius, centerY + halfHeight), false));

            sealingFigure.IsClosed = true;
            sealingGeometry.Figures.Add(sealingFigure);
            sealingFaceRight.Data = sealingGeometry;
            FlangeCanvas.Children.Add(sealingFaceRight);

            // 密封面突出部分（左侧）
            var sealingFaceLeft = new Path
            {
                Stroke = new SolidColorBrush(Color.FromRgb(200, 100, 0)),
                StrokeThickness = 2,
                Fill = new SolidColorBrush(Color.FromRgb(255, 180, 100))
            };

            var sealingGeometryLeft = new PathGeometry();
            var sealingFigureLeft = new PathFigure
            {
                StartPoint = new Point(centerX - innerRadius, centerY - halfHeight)
            };

            sealingFigureLeft.Segments.Add(new LineSegment(new Point(centerX - sealingRadius, centerY - halfHeight), false));
            sealingFigureLeft.Segments.Add(new LineSegment(new Point(centerX - sealingRadius, centerY + halfHeight), false));
            sealingFigureLeft.Segments.Add(new LineSegment(new Point(centerX - innerRadius, centerY + halfHeight), false));

            sealingFigureLeft.IsClosed = true;
            sealingGeometryLeft.Figures.Add(sealingFigureLeft);
            sealingFaceLeft.Data = sealingGeometryLeft;
            FlangeCanvas.Children.Add(sealingFaceLeft);
        }

        /// <summary>
        /// 绘制螺栓孔剖面
        /// </summary>
        private void DrawBoltHolesSection(double centerX, double centerY, double boltCenterRadius, double boltHoleRadius, double thickness, int boltCount)
        {
            double halfHeight = (centerX + boltCenterRadius + boltHoleRadius - centerX) * 0.3;

            for (int i = 0; i < boltCount; i++)
            {
                double angle = (2 * Math.PI * i) / boltCount - Math.PI / 2;
                double boltX = centerX + boltCenterRadius * Math.Cos(angle);
                double boltY = centerY + boltCenterRadius * Math.Sin(angle);

                // 判断是否在剖面上（接近垂直线）
                if (Math.Abs(Math.Cos(angle)) > 0.9)
                {
                    // 绘制螺栓孔剖面
                    var boltHole = new Path
                    {
                        Stroke = new SolidColorBrush(Color.FromRgb(80, 80, 80)),
                        StrokeThickness = 1.5,
                        Fill = new SolidColorBrush(Color.FromRgb(240, 240, 240))
                    };

                    var holeGeometry = new PathGeometry();
                    var holeFigure = new PathFigure
                    {
                        StartPoint = new Point(boltX, centerY - halfHeight)
                    };

                    holeFigure.Segments.Add(new LineSegment(new Point(boltX, centerY + halfHeight), false));
                    holeFigure.IsClosed = false;
                    holeGeometry.Figures.Add(holeFigure);
                    boltHole.Data = holeGeometry;
                    FlangeCanvas.Children.Add(boltHole);
                }
                else
                {
                    // 绘制螺栓孔位置标记（圆形）
                    Ellipse boltHole = new Ellipse
                    {
                        Width = boltHoleRadius * 2,
                        Height = boltHoleRadius * 2,
                        Stroke = new SolidColorBrush(Color.FromRgb(100, 100, 100)),
                        StrokeThickness = 1.5,
                        Fill = new SolidColorBrush(Color.FromRgb(220, 220, 220))
                    };
                    Canvas.SetLeft(boltHole, boltX - boltHoleRadius);
                    Canvas.SetTop(boltHole, boltY - boltHoleRadius);
                    FlangeCanvas.Children.Add(boltHole);
                }
            }
        }

        /// <summary>
        /// 绘制剖面纹理
        /// </summary>
        private void DrawSectionTexture(double centerX, double centerY, double outerRadius, double thickness)
        {
            double halfHeight = outerRadius * 0.6;

            // 绘制金属纹理线（斜线）
            for (int x = (int)(centerX - outerRadius); x <= (int)(centerX + outerRadius); x += 8)
            {
                if (Math.Abs(x - centerX) < 10) continue; // 跳过中心区域

                var textureLine = new Line
                {
                    X1 = x,
                    Y1 = centerY - halfHeight,
                    X2 = x + 3,
                    Y2 = centerY - halfHeight + 6,
                    Stroke = new SolidColorBrush(Color.FromRgb(150, 150, 160)),
                    StrokeThickness = 0.5,
                    Opacity = 0.6
                };
                FlangeCanvas.Children.Add(textureLine);
            }
        }

        /// <summary>
        /// 绘制剖面标线
        /// </summary>
        private void DrawSectionLines(double centerX, double centerY, double outerRadius, double innerRadius, double thickness)
        {
            double halfHeight = outerRadius * 0.6;

            // 外轮廓标线
            var outerBorder = new Line
            {
                X1 = centerX - outerRadius,
                Y1 = centerY - halfHeight,
                X2 = centerX - outerRadius,
                Y2 = centerY + halfHeight,
                Stroke = new SolidColorBrush(Color.FromRgb(50, 50, 50)),
                StrokeThickness = 2.5
            };
            FlangeCanvas.Children.Add(outerBorder);

            // 内轮廓标线
            var innerBorder = new Line
            {
                X1 = centerX + innerRadius,
                Y1 = centerY - halfHeight,
                X2 = centerX + innerRadius,
                Y2 = centerY + halfHeight,
                Stroke = new SolidColorBrush(Color.FromRgb(50, 50, 50)),
                StrokeThickness = 2.5
            };
            FlangeCanvas.Children.Add(innerBorder);

            // 上边缘标线
            var topBorder = new Line
            {
                X1 = centerX - outerRadius,
                Y1 = centerY - halfHeight,
                X2 = centerX + outerRadius,
                Y2 = centerY - halfHeight,
                Stroke = new SolidColorBrush(Color.FromRgb(50, 50, 50)),
                StrokeThickness = 2.5
            };
            FlangeCanvas.Children.Add(topBorder);

            // 下边缘标线
            var bottomBorder = new Line
            {
                X1 = centerX - outerRadius,
                Y1 = centerY + halfHeight,
                X2 = centerX + outerRadius,
                Y2 = centerY + halfHeight,
                Stroke = new SolidColorBrush(Color.FromRgb(50, 50, 50)),
                StrokeThickness = 2.5
            };
            FlangeCanvas.Children.Add(bottomBorder);
        }

        /// <summary>
        /// 绘制法兰侧面
        /// </summary>
        private void DrawFlangeSide(double centerX, double centerY, Models.Flange flange, double scale, bool isBack)
        {
            double outerRadius = (flange.OutsideDiameter * scale) / 2;
            double innerRadius = (flange.InsideDiameterSeriesA * scale) / 2;
            double extrusion = flange.FlangeHeight * scale * 0.8;

            // 外侧面
            var outerSide = new Path
            {
                Stroke = new SolidColorBrush(isBack ? Color.FromRgb(70, 130, 180) : Color.FromRgb(100, 149, 237)),
                StrokeThickness = 1.5,
                Fill = new SolidColorBrush(isBack ? Color.FromRgb(135, 206, 250) : Color.FromRgb(176, 196, 222))
            };

            var sideGeometry = new PathGeometry();
            var outerFigure = new PathFigure
            {
                StartPoint = new Point(centerX - outerRadius, centerY),
                IsClosed = true
            };
            outerFigure.Segments.Add(new ArcSegment(
                new Point(centerX - outerRadius, centerY),
                new Size(outerRadius, outerRadius * 0.3),
                0,
                false,
                SweepDirection.Clockwise,
                true));

            // 内侧面
            var innerSide = new Path
            {
                Stroke = new SolidColorBrush(isBack ? Color.FromRgb(100, 100, 100) : Color.FromRgb(140, 140, 140)),
                StrokeThickness = 1,
                Fill = new SolidColorBrush(isBack ? Color.FromRgb(180, 180, 180) : Color.FromRgb(200, 200, 200))
            };

            var innerFigure = new PathFigure
            {
                StartPoint = new Point(centerX - innerRadius, centerY),
                IsClosed = true
            };
            innerFigure.Segments.Add(new ArcSegment(
                new Point(centerX - innerRadius, centerY),
                new Size(innerRadius, innerRadius * 0.3),
                0,
                false,
                SweepDirection.Clockwise,
                true));

            sideGeometry.Figures.Add(outerFigure);
            sideGeometry.Figures.Add(innerFigure);
            outerSide.Data = sideGeometry;
            FlangeCanvas.Children.Add(outerSide);

            // 侧边连接线
            var sideConnector = new Path
            {
                Stroke = new SolidColorBrush(Color.FromRgb(120, 120, 140)),
                StrokeThickness = 1,
                Fill = new SolidColorBrush(Color.FromRgb(150, 160, 180))
            };
            FlangeCanvas.Children.Add(sideConnector);
        }

        /// <summary>
        /// 绘制法兰顶面
        /// </summary>
        private void DrawFlangeTop(double centerX, double centerY, Models.Flange flange, double scale)
        {
            double outerRadius = (flange.OutsideDiameter * scale) / 2;
            double innerRadius = (flange.InsideDiameterSeriesA * scale) / 2;
            double boltCenterRadius = (flange.BoltCircleDiameter * scale) / 2;

            // 外圆环（带有金属光泽）
            Ellipse outerRing = new Ellipse
            {
                Width = outerRadius * 2,
                Height = outerRadius * 2,
                Stroke = new SolidColorBrush(Color.FromRgb(65, 105, 225)),
                StrokeThickness = 2.5,
                Fill = CreateMetalGradient(outerRadius, Color.FromRgb(200, 220, 255), Color.FromRgb(150, 180, 220))
            };
            Canvas.SetLeft(outerRing, centerX - outerRadius);
            Canvas.SetTop(outerRing, centerY - outerRadius);
            FlangeCanvas.Children.Add(outerRing);

            // 螺栓孔中心圆（虚线）
            Ellipse boltCircle = new Ellipse
            {
                Width = boltCenterRadius * 2,
                Height = boltCenterRadius * 2,
                Stroke = new SolidColorBrush(Color.FromRgb(100, 100, 100)),
                StrokeThickness = 1,
                StrokeDashArray = new DoubleCollection { 4, 4 }
            };
            Canvas.SetLeft(boltCircle, centerX - boltCenterRadius);
            Canvas.SetTop(boltCircle, centerY - boltCenterRadius);
            FlangeCanvas.Children.Add(boltCircle);

            // 内圆（内部）
            Ellipse innerRing = new Ellipse
            {
                Width = innerRadius * 2,
                Height = innerRadius * 2,
                Stroke = new SolidColorBrush(Color.FromRgb(70, 70, 70)),
                StrokeThickness = 2,
                Fill = CreateMetalGradient(innerRadius, Color.FromRgb(230, 230, 230), Color.FromRgb(180, 180, 180))
            };
            Canvas.SetLeft(innerRing, centerX - innerRadius);
            Canvas.SetTop(innerRing, centerY - innerRadius);
            FlangeCanvas.Children.Add(innerRing);
        }

        /// <summary>
        /// 绘制螺栓孔3D效果
        /// </summary>
        private void DrawBoltHoles3D(double centerX, double centerY, Models.Flange flange, double scale, double extrusion)
        {
            double boltCenterRadius = (flange.BoltCircleDiameter * scale) / 2;
            double boltHoleRadius = (flange.BoltHoleDiameter * scale) / 2;
            int boltCount = flange.BoltCount;

            for (int i = 0; i < boltCount; i++)
            {
                double angle = (2 * Math.PI * i) / boltCount - Math.PI / 2;
                double boltX = centerX + boltCenterRadius * Math.Cos(angle);
                double boltY = centerY + boltCenterRadius * Math.Sin(angle);

                // 螺栓孔阴影（立体效果）
                Ellipse boltShadow = new Ellipse
                {
                    Width = boltHoleRadius * 2 + 2,
                    Height = boltHoleRadius * 2 + 2,
                    Fill = new SolidColorBrush(Color.FromRgb(180, 180, 180)),
                    Opacity = 0.5
                };
                Canvas.SetLeft(boltShadow, boltX - boltHoleRadius - 1);
                Canvas.SetTop(boltShadow, boltY - boltHoleRadius - 1);
                FlangeCanvas.Children.Add(boltShadow);

                // 螺栓孔
                Ellipse boltHole = new Ellipse
                {
                    Width = boltHoleRadius * 2,
                    Height = boltHoleRadius * 2,
                    Stroke = new SolidColorBrush(Color.FromRgb(60, 60, 60)),
                    StrokeThickness = 1.5,
                    Fill = new SolidColorBrush(Color.FromRgb(240, 240, 240))
                };
                Canvas.SetLeft(boltHole, boltX - boltHoleRadius);
                Canvas.SetTop(boltHole, boltY - boltHoleRadius);
                FlangeCanvas.Children.Add(boltHole);

                // 螺栓孔内阴影（模拟深度）
                Ellipse boltInnerShadow = new Ellipse
                {
                    Width = boltHoleRadius * 2 * 0.7,
                    Height = boltHoleRadius * 2 * 0.7,
                    Fill = new RadialGradientBrush(
                        Color.FromRgb(150, 150, 150),
                        Color.FromRgb(220, 220, 220))
                    {
                        GradientOrigin = new Point(0.3, 0.3)
                    }
                };
                Canvas.SetLeft(boltInnerShadow, boltX - boltHoleRadius * 0.7);
                Canvas.SetTop(boltInnerShadow, boltY - boltHoleRadius * 0.7);
                FlangeCanvas.Children.Add(boltInnerShadow);
            }
        }

        /// <summary>
        /// 绘制密封面3D环面
        /// </summary>
        private void DrawSealingFace3D(double centerX, double centerY, Models.Flange flange, double scale, double extrusion)
        {
            double sealingRadius = (flange.SealingFaceDiameter * scale) / 2;
            double innerRadius = (flange.InsideDiameterSeriesA * scale) / 2;

            // 密封环面
            Ellipse sealingRing = new Ellipse
            {
                Width = sealingRadius * 2,
                Height = sealingRadius * 2,
                Stroke = new SolidColorBrush(Color.FromRgb(255, 140, 0)),
                StrokeThickness = 2,
                Fill = new RadialGradientBrush(
                    Color.FromRgb(255, 200, 150),
                    Color.FromRgb(255, 160, 100))
                {
                    GradientOrigin = new Point(0.3, 0.3),
                    RadiusX = 0.7,
                    RadiusY = 0.7
                }
            };
            Canvas.SetLeft(sealingRing, centerX - sealingRadius);
            Canvas.SetTop(sealingRing, centerY - sealingRadius);
            FlangeCanvas.Children.Add(sealingRing);

            // 密封面高光
            Ellipse sealingHighlight = new Ellipse
            {
                Width = sealingRadius * 0.8,
                Height = sealingRadius * 0.8,
                Fill = new RadialGradientBrush(
                    Color.FromArgb(100, 255, 255, 255),
                    Colors.Transparent)
                {
                    GradientOrigin = new Point(0.2, 0.2)
                }
            };
            Canvas.SetLeft(sealingHighlight, centerX - sealingRadius * 0.4);
            Canvas.SetTop(sealingHighlight, centerY - sealingRadius * 0.4);
            FlangeCanvas.Children.Add(sealingHighlight);
        }

        /// <summary>
        /// 绘制高光效果
        /// </summary>
        private void DrawHighlights(double centerX, double centerY, double outerRadius, double innerRadius)
        {
            // 外环高光
            Ellipse outerHighlight = new Ellipse
            {
                Width = outerRadius * 1.2,
                Height = outerRadius * 1.2,
                Fill = new RadialGradientBrush(
                    Color.FromArgb(60, 255, 255, 255),
                    Colors.Transparent)
                {
                    GradientOrigin = new Point(0.2, 0.2)
                }
            };
            Canvas.SetLeft(outerHighlight, centerX - outerRadius * 0.6);
            Canvas.SetTop(outerHighlight, centerY - outerRadius * 0.6);
            FlangeCanvas.Children.Add(outerHighlight);

            // 内环高光
            Ellipse innerHighlight = new Ellipse
            {
                Width = innerRadius * 0.6,
                Height = innerRadius * 0.6,
                Fill = new RadialGradientBrush(
                    Color.FromArgb(80, 255, 255, 255),
                    Colors.Transparent)
                {
                    GradientOrigin = new Point(0.25, 0.25)
                }
            };
            Canvas.SetLeft(innerHighlight, centerX - innerRadius * 0.3);
            Canvas.SetTop(innerHighlight, centerY - innerRadius * 0.3);
            FlangeCanvas.Children.Add(innerHighlight);
        }

        /// <summary>
        /// 绘制剖面尺寸标注
        /// </summary>
        private void DrawSectionDimensions(double centerX, double centerY, Models.Flange flange, double scale)
        {
            double outerRadius = (flange.OutsideDiameter * scale) / 2;
            double innerRadius = (flange.InsideDiameterSeriesA * scale) / 2;
            double halfHeight = outerRadius * 0.6;

            // 外径标注（上部）
            DrawSectionDimension(
                centerX - outerRadius, centerY - halfHeight - 25,
                centerX + outerRadius, centerY - halfHeight - 25,
                $"D = {flange.OutsideDiameter:F1}",
                Colors.DarkRed
            );

            // 内径标注（下部）
            DrawSectionDimension(
                centerX - innerRadius, centerY + halfHeight + 25,
                centerX + innerRadius, centerY + halfHeight + 25,
                $"d = {flange.InsideDiameterSeriesA:F1}",
                Colors.DarkGreen
            );

            // 厚度标注（右侧）
            DrawSectionDimension(
                centerX + outerRadius + 15, centerY - halfHeight,
                centerX + outerRadius + 15, centerY + halfHeight,
                $"T = {flange.FlangeHeight:F1}",
                Colors.DarkBlue
            );

            // 法兰宽度标注
            DrawSectionDimension(
                centerX - outerRadius - 15, centerY - halfHeight,
                centerX - innerRadius, centerY - halfHeight,
                $"W = {(flange.OutsideDiameter - flange.InsideDiameterSeriesA) / 2:F1}",
                Colors.Purple
            );

            // 螺栓孔中心圆标注
            double boltCenterRadius = (flange.BoltCircleDiameter * scale) / 2;
            DrawSectionDimension(
                centerX - boltCenterRadius, centerY - halfHeight - 40,
                centerX + boltCenterRadius, centerY - halfHeight - 40,
                $"PCD = {flange.BoltCircleDiameter:F1}",
                Colors.DarkOrange
            );
        }

        /// <summary>
        /// 绘制剖面标注线
        /// </summary>
        private void DrawSectionDimension(double x1, double y1, double x2, double y2, string text, Color color)
        {
            // 标注线
            Line line = new Line
            {
                X1 = x1, Y1 = y1,
                X2 = x2, Y2 = y2,
                Stroke = new SolidColorBrush(color),
                StrokeThickness = 1.5
            };
            FlangeCanvas.Children.Add(line);

            // 端点箭头
            DrawArrowHead(x1, y1, x2, y2, color);

            // 标注文本
            TextBlock textBlock = new TextBlock
            {
                Text = text,
                FontSize = 11,
                Foreground = new SolidColorBrush(color),
                FontWeight = FontWeights.Bold,
                Effect = new System.Windows.Media.Effects.DropShadowEffect
                {
                    Color = Colors.White,
                    Direction = 315,
                    ShadowDepth = 1,
                    BlurRadius = 1,
                    Opacity = 0.8
                }
            };

            double textX = (x1 + x2) / 2;
            double textY = (y1 + y2) / 2;

            Canvas.SetLeft(textBlock, textX - 35);
            Canvas.SetTop(textBlock, textY - 10);
            FlangeCanvas.Children.Add(textBlock);
        }

        /// <summary>
        /// 绘制箭头
        /// </summary>
        private void DrawArrowHead(double x1, double y1, double x2, double y2, Color color)
        {
            double arrowSize = 8;

            // 起点箭头
            var arrow1 = new Polygon
            {
                Fill = new SolidColorBrush(color),
                Points = new PointCollection
                {
                    new Point(x1, y1),
                    new Point(x1 + arrowSize, y1 - arrowSize / 2),
                    new Point(x1 + arrowSize, y1 + arrowSize / 2)
                }
            };
            FlangeCanvas.Children.Add(arrow1);

            // 终点箭头
            var arrow2 = new Polygon
            {
                Fill = new SolidColorBrush(color),
                Points = new PointCollection
                {
                    new Point(x2, y2),
                    new Point(x2 - arrowSize, y2 - arrowSize / 2),
                    new Point(x2 - arrowSize, y2 + arrowSize / 2)
                }
            };
            FlangeCanvas.Children.Add(arrow2);
        }

        /// <summary>
        /// 绘制标注线3D
        /// </summary>
        private void DrawDimensionLine3D(double x1, double y1, double x2, double y2, string text, Color color)
        {
            // 标注线
            Line line = new Line
            {
                X1 = x1, Y1 = y1,
                X2 = x2, Y2 = y2,
                Stroke = new SolidColorBrush(color),
                StrokeThickness = 1.5
            };
            FlangeCanvas.Children.Add(line);

            // 端点圆圈
            Ellipse startDot = new Ellipse
            {
                Width = 4, Height = 4,
                Fill = new SolidColorBrush(color)
            };
            Canvas.SetLeft(startDot, x1 - 2);
            Canvas.SetTop(startDot, y1 - 2);
            FlangeCanvas.Children.Add(startDot);

            Ellipse endDot = new Ellipse
            {
                Width = 4, Height = 4,
                Fill = new SolidColorBrush(color)
            };
            Canvas.SetLeft(endDot, x2 - 2);
            Canvas.SetTop(endDot, y2 - 2);
            FlangeCanvas.Children.Add(endDot);

            // 标注文本
            TextBlock textBlock = new TextBlock
            {
                Text = text,
                FontSize = 10,
                Foreground = new SolidColorBrush(color),
                FontWeight = FontWeights.Bold,
                Effect = new System.Windows.Media.Effects.DropShadowEffect
                {
                    Color = Colors.White,
                    Direction = 315,
                    ShadowDepth = 1,
                    BlurRadius = 1,
                    Opacity = 0.8
                }
            };

            double textX = (x1 + x2) / 2;
            double textY = (y1 + y2) / 2;

            Canvas.SetLeft(textBlock, textX - 30);
            Canvas.SetTop(textBlock, textY - 8);
            FlangeCanvas.Children.Add(textBlock);
        }

        /// <summary>
        /// 创建金属质感渐变
        /// </summary>
        private RadialGradientBrush CreateMetalGradient(double radius, Color lightColor, Color darkColor)
        {
            var gradient = new RadialGradientBrush(
                Color.FromArgb(180, lightColor.R, lightColor.G, lightColor.B),
                darkColor)
            {
                GradientOrigin = new Point(0.3, 0.3),
                RadiusX = 0.8,
                RadiusY = 0.8
            };

            gradient.GradientStops.Insert(0, new GradientStop(lightColor, 0.0));
            gradient.GradientStops.Insert(1, new GradientStop(Color.FromArgb(200, lightColor.R, lightColor.G, lightColor.B), 0.3));
            gradient.GradientStops.Insert(2, new GradientStop(Color.FromArgb(220, lightColor.R, lightColor.G, lightColor.B), 0.6));

            return gradient;
        }

        /// <summary>
        /// 创建剖面金属质感渐变
        /// </summary>
        private LinearGradientBrush CreateMetalGradientBody()
        {
            var gradient = new LinearGradientBrush
            {
                StartPoint = new Point(0, 0),
                EndPoint = new Point(1, 1)
            };

            gradient.GradientStops.Add(new GradientStop(Color.FromRgb(200, 210, 220), 0.0));
            gradient.GradientStops.Add(new GradientStop(Color.FromRgb(180, 190, 200), 0.3));
            gradient.GradientStops.Add(new GradientStop(Color.FromRgb(160, 170, 180), 0.7));
            gradient.GradientStops.Add(new GradientStop(Color.FromRgb(140, 150, 160), 1.0));

            return gradient;
        }

        private void CloseButton_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }
    }
}
