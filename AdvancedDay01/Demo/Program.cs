
using Demo.exmple02;
using Demo.expmle01;



namespace Demo
{
    internal class Program
    {
        static void Main(string[] args)
        {


            #region Exmple01
            //int a = 10, b = 20;
            //Helper.Swap<int>(ref a, ref b);

            //Console.WriteLine(a);
            //Console.WriteLine(b);


            //decimal M = 10.10M, L = 12.12M;

            //Helper.Swap<decimal>(ref M, ref L);


            //Console.WriteLine(M);
            //Console.WriteLine(L);


            //Point P1 = new Point()
            //{
            //    x = 10
            //    , y = 20
            //};
            //Point P2 = new Point()
            //{
            //    x = 100
            //   ,
            //    y = 200
            //};


            //Helper.Swap(ref P1, ref P2);

            //Console.WriteLine(P1);
            //Console.WriteLine(P2);

            #endregion

            //int[] array = { 1, 2, 3 , 50 ,20 ,70 ,98 };
            //Console.WriteLine(Helper.LinearSearch(array, 50));

            #region exmple02
            //Emplyee emp01 = new Emplyee(10, "ola" , 3000);
            //Emplyee emp02 = new Emplyee(10, "ola", 3000);

            //if (emp01.Equals(emp02)) // as Employee a class '==' compare references , as Employee is a struct  '==' overloaded
            //    Console.WriteLine("Equals");
            //else
            //    Console.WriteLine("Not Equals");



            //Point[] points =
            //{
            //    new Point(1,2),
            //    new Point(10,20),
            //    new Point(100,200),
            //    new Point(1000,2000)
            //};



            //Point value = new Point(x:10,y:20);

            //int index = Helper<Point>.LinearSearch(points, value);

            //Console.WriteLine($"Point {value} : is Indes {index}");


            //Emplyee[] emplyees =
            //{
            //    new Emplyee(10 , "ola" , 3000),
            //    new Emplyee(20, "nabil", 5000),
            //    new Emplyee(30 , "omar", 6000),
            //    new Emplyee(40, "nour" , 2000)
            //};

            //Emplyee emplyee1 = new Emplyee(10, "ola", 3000);

            //int index = Helper<Emplyee>.LinearSearch(emplyees, emplyee1);

            //Console.WriteLine($"Employee {emplyee1} is index {index}");



            #endregion


            //Emplyee emp01 = new Emplyee(10, "ola", 3000);
            //Emplyee emp02 = null;

            //Console.WriteLine(emp01.Equals(emp02));


            //Console.WriteLine($"hashCode emp01 {emp01.GetHashCode()}");
            //Console.WriteLine($"hashCode emp02 {emp02.GetHashCode()}");





            #region Bubble Sort
            //int[] array01 = { 1, 2, 3 , 10 ,5 ,4, 20, 15 , 6 ,8 ,7 };    

            //Helper<int>.BubbleSort(array01);

            //for (int i = 0; i < array01.Length; i++) {
            //    Console.Write(array01[i]);
            //}



            Emplyee[] emplyees =
            {
                new Emplyee(10 , "ola" , 3000),
                new Emplyee(20, "nabil", 5000),
                new Emplyee(30 , "omar", 6000),
                new Emplyee(40, "nour" , 2000)
            };

            Helper<Emplyee>.BubbleSort(emplyees);

            foreach (Emplyee emplyee in emplyees)
                Console.WriteLine(emplyee);

            #endregion

        }

    }
}
