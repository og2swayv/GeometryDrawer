namespace WpfApp1
{
    public class Point2D
    {
        private int X;
        private int Y;

        public Point2D(int x, int y)
        {
            this.X = x;
            this.Y = y;
        }

        public int getX()
        {
            return X;
        }

        public int getY()
        {
            return Y;
        }

        public void addX(int x)
        {
            X += x;
        }

        public void addY(int y)
        {
            Y += y;
        }
    }
}