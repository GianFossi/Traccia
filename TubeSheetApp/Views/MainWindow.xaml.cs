using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Shapes;
using TubeSheetApp.ViewModels;

namespace TubeSheetApp.Views
{
    public partial class MainWindow : Window
    {
        private MainViewModel Vm => (MainViewModel)DataContext;

        public MainWindow()
        {
            InitializeComponent();
            Vm.PropertyChanged += (_, e) =>
            {
                if (e.PropertyName == nameof(MainViewModel.TubePositions))
                {
                    DrawTubes();
                }
            };

            Loaded += (_, _) => DrawTubes();
        }

        private void TubeCanvas_SizeChanged(object sender, SizeChangedEventArgs e) => DrawTubes();

        private void DrawTubes()
        {
            TubeCanvas.Children.Clear();
            var positions = Vm.TubePositions;
            if (positions == null || positions.Length == 0)
            {
                return;
            }

            double cw = TubeCanvas.ActualWidth;
            double ch = TubeCanvas.ActualHeight;
            if (cw < 10 || ch < 10)
            {
                return;
            }

            double tsRadius = Vm.TubeSheetDiameter / 2.0;
            double scale = Math.Min(cw, ch) / (Vm.TubeSheetDiameter * 1.05);
            double cx = cw / 2.0;
            double cy = ch / 2.0;

            double rPx = tsRadius * scale;
            var boundary = new Ellipse
            {
                Width = rPx * 2,
                Height = rPx * 2,
                Stroke = new SolidColorBrush(Color.FromRgb(40, 100, 180)),
                StrokeThickness = 2,
                Fill = new SolidColorBrush(Color.FromArgb(20, 200, 200, 255))
            };
            Canvas.SetLeft(boundary, cx - rPx);
            Canvas.SetTop(boundary, cy - rPx);
            TubeCanvas.Children.Add(boundary);

            if (Vm.NumberOfPasses > 1 && Vm.PassPartitionWidth > 0.0)
            {
                double laneWidth = Vm.PassPartitionWidth * scale;
                var lane = new Rectangle
                {
                    Width = laneWidth,
                    Height = rPx * 2,
                    Fill = new SolidColorBrush(Color.FromArgb(40, 220, 53, 69))
                };
                Canvas.SetLeft(lane, cx - laneWidth / 2.0);
                Canvas.SetTop(lane, cy - rPx);
                TubeCanvas.Children.Add(lane);
            }

            double tubeR = Math.Max((Vm.TubeOD / 2.0) * scale, 1.5);
            var fill = new SolidColorBrush(Color.FromRgb(173, 216, 230));
            var stroke = new SolidColorBrush(Color.FromRgb(31, 97, 141));

            foreach (var p in positions)
            {
                double px = cx + p.X * scale;
                double py = cy - p.Y * scale;

                var ellipse = new Ellipse
                {
                    Width = tubeR * 2,
                    Height = tubeR * 2,
                    Fill = fill,
                    Stroke = stroke,
                    StrokeThickness = 0.5
                };
                Canvas.SetLeft(ellipse, px - tubeR);
                Canvas.SetTop(ellipse, py - tubeR);
                TubeCanvas.Children.Add(ellipse);
            }
        }
    }
}
