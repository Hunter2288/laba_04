namespace task_01
{
    
    internal class Program
    {
        static void Main(string[] args)
        {
            List<Point> point = new List<Point>();
            Console.WriteLine("Enter points of rectangel: ");
            string input = Console.ReadLine()!;
            string[] arr = input.Split();
            int xl = int.Parse(arr[0]);
            int yl = int.Parse(arr[1]);
            int xR = int.Parse(arr[2]);
            int yR = int.Parse(arr[3]);
            Rectangle rec = new Rectangle(xl,yl,xR,yR);
            Console.WriteLine("Enter count of points: ");
            int n = int.Parse(Console.ReadLine()!);
            for(int i = 0; i < n; i++)
            {
                string inp = Console.ReadLine()!;
                string[] ar = inp.Split();
                int x = int.Parse(ar[0]);
                int y = int.Parse(ar[1]);
                Point p = new Point(x, y);
                point.Add(p);
            }
            foreach(Point p in point)
            {
                if (rec.Contains(p))
                {
                    Console.WriteLine("true");
                }
                else
                {
                    Console.WriteLine("false");
                }
            }
        }
    }
}

