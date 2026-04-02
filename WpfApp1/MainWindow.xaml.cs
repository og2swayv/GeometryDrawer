using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Media;
using System.Windows.Shapes;

namespace WpfApp1
{
    public partial class MainWindow : Window
    {
        private Random rnd = new Random();

        private List<Triangle> triangles = new List<Triangle>();
        private List<RectangleShape> rectangles = new List<RectangleShape>();

        public MainWindow()
        {
            InitializeComponent();
        }

        public void DrawLine(Point2D p1, Point2D p2)
        {
            Line line = new Line();
            line.Stroke = Brushes.Red;
            line.StrokeThickness = 3;

            line.X1 = p1.getX();
            line.Y1 = p1.getY();
            line.X2 = p2.getX();
            line.Y2 = p2.getY();

            Scene.Children.Add(line);
        }

        public void DrawTriangle(Triangle tr)
        {
            DrawLine(tr.getP1(), tr.getP2());
            DrawLine(tr.getP2(), tr.getP3());
            DrawLine(tr.getP3(), tr.getP1());
        }

        public void DrawRectangle(RectangleShape rect)
        {
            DrawLine(rect.getP1(), rect.getP2());
            DrawLine(rect.getP2(), rect.getP3());
            DrawLine(rect.getP3(), rect.getP4());
            DrawLine(rect.getP4(), rect.getP1());
        }

        public void ClearScene()
        {
            Scene.Children.Clear();
        }

        public void RedrawAllShapes()
        {
            ClearScene();

            foreach (Triangle tr in triangles)
            {
                DrawTriangle(tr);
            }

            foreach (RectangleShape rect in rectangles)
            {
                DrawRectangle(rect);
            }
        }

        private void RandomTriangle_Click(object sender, RoutedEventArgs e)
        {
            Point2D p1 = new Point2D(rnd.Next(20, 300), rnd.Next(20, 300));
            Point2D p2 = new Point2D(rnd.Next(100, 500), rnd.Next(20, 300));
            Point2D p3 = new Point2D(rnd.Next(50, 400), rnd.Next(100, 400));

            Triangle tr = new Triangle(p1, p2, p3);
            triangles.Add(tr);

            RedrawAllShapes();
        }

        private void RandomRectangle_Click(object sender, RoutedEventArgs e)
        {
            int startX = rnd.Next(20, 400);
            int startY = rnd.Next(20, 300);
            int width = rnd.Next(60, 180);
            int height = rnd.Next(60, 180);

            RectangleShape rect = new RectangleShape(new Point2D(startX, startY), width, height);
            rectangles.Add(rect);

            RedrawAllShapes();
        }

        private void CreateSquare_Click(object sender, RoutedEventArgs e)
        {
            int x;
            int y;
            int size;

            bool isXCorrect = int.TryParse(SquareXTextBox.Text, out x);
            bool isYCorrect = int.TryParse(SquareYTextBox.Text, out y);
            bool isSizeCorrect = int.TryParse(SquareSizeTextBox.Text, out size);

            if (!isXCorrect || !isYCorrect || !isSizeCorrect || size <= 0)
            {
                MessageBox.Show("Введите корректные данные для квадрата.");
                return;
            }

            RectangleShape square = new RectangleShape(new Point2D(x, y), size, size);
            rectangles.Add(square);

            RedrawAllShapes();
        }

        private void Move_Click(object sender, RoutedEventArgs e)
        {
            int dx;
            int dy;

            bool isDxCorrect = int.TryParse(MoveXTextBox.Text, out dx);
            bool isDyCorrect = int.TryParse(MoveYTextBox.Text, out dy);

            if (!isDxCorrect || !isDyCorrect)
            {
                MessageBox.Show("Введите корректные значения сдвига.");
                return;
            }

            foreach (Triangle tr in triangles)
            {
                tr.addX(dx);
                tr.addY(dy);
            }

            foreach (RectangleShape rect in rectangles)
            {
                rect.addX(dx);
                rect.addY(dy);
            }

            RedrawAllShapes();
        }

        private void ClearScene_Click(object sender, RoutedEventArgs e)
        {
            triangles.Clear();
            rectangles.Clear();
            ClearScene();
        }
    }
}