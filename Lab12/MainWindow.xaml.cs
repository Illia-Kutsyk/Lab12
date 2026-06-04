using System;
using System.IO;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;

namespace Lab12
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            DrawTarget();
        }

        private void DrawTarget()
        {
            MainCanvas.Children.Clear();

            double centerX = MainCanvas.Width / 2;
            double centerY = MainCanvas.Height / 2;

            DrawCircle(centerX, centerY, 300, Brushes.Red);
            DrawCircle(centerX, centerY, 240, Brushes.White);
            DrawCircle(centerX, centerY, 180, Brushes.Black);
            DrawCircle(centerX, centerY, 120, Brushes.White);
            DrawCircle(centerX, centerY, 60, Brushes.Black);
        }

        private void DrawCircle(double centerX, double centerY, double diameter, Brush fill)
        {
            Ellipse ellipse = new Ellipse
            {
                Width = diameter,
                Height = diameter,
                Fill = fill,
                Stroke = Brushes.Black,
                StrokeThickness = 2
            };

            Canvas.SetLeft(ellipse, centerX - diameter / 2);
            Canvas.SetTop(ellipse, centerY - diameter / 2);

            MainCanvas.Children.Add(ellipse);
        }

        private void SaveButton_Click(object sender, RoutedEventArgs e)
        {
            RenderTargetBitmap bitmap = new RenderTargetBitmap(
                (int)MainCanvas.Width,
                (int)MainCanvas.Height,
                96,
                96,
                PixelFormats.Pbgra32);

            bitmap.Render(MainCanvas);

            PngBitmapEncoder encoder = new PngBitmapEncoder();
            encoder.Frames.Add(BitmapFrame.Create(bitmap));

            string filePath = System.IO.Path.Combine(
                Environment.CurrentDirectory,
                "target.png");

            using (FileStream stream = new FileStream(filePath, FileMode.Create))
            {
                encoder.Save(stream);
            }

            MessageBox.Show(
                "Зображення збережено:\n" + filePath,
                "Успіх",
                MessageBoxButton.OK,
                MessageBoxImage.Information);
        }
    }
}