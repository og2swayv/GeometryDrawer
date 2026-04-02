namespace WpfApp1
{
    public class RectangleShape
    {
        private Point2D p1;
        private Point2D p2;
        private Point2D p3;
        private Point2D p4;

        public RectangleShape(Point2D startPoint, int width, int height)
        {
            p1 = startPoint;
            p2 = new Point2D(startPoint.getX() + width, startPoint.getY());
            p3 = new Point2D(startPoint.getX() + width, startPoint.getY() + height);
            p4 = new Point2D(startPoint.getX(), startPoint.getY() + height);
        }

        public Point2D getP1()
        {
            return p1;
        }

        public Point2D getP2()
        {
            return p2;
        }

        public Point2D getP3()
        {
            return p3;
        }

        public Point2D getP4()
        {
            return p4;
        }

        public void addX(int x)
        {
            p1.addX(x);
            p2.addX(x);
            p3.addX(x);
            p4.addX(x);
        }

        public void addY(int y)
        {
            p1.addY(y);
            p2.addY(y);
            p3.addY(y);
            p4.addY(y);
        }
    }
}