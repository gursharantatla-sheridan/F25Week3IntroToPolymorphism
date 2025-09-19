namespace F25Week3IntroToPolymorphism
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //Add(4, 4);
            //Add("hello ", "world");

            //Add(3, 4, 5);

            int[] arr = { 2, 3, 4 };

            Add(arr);
            Add(4, 5, 6, 76, 8, 9, 8, 7, 6, 5, 4, 3);



            BaseClass objBase = new BaseClass();
            objBase.Show();

            //DerivedClass objDerived = new DerivedClass();
            //objDerived.Show();

            objBase = new DerivedClass();
            objBase.Show();

        }

        static void Add(int n1)
        {

        }

        static void Add(params int[] n1)
        {

        }

        //static void Add(int[] n1)
        //{

        //}

        static void Add(int n1, int n2)
        {

        }

        //static int Add(int n1, int n2)
        //{

        //}

        static void Add(string n1, string n2)
        {

        }

        static void Add(int n3, int n4, int n5)
        {

        }

        static void Add(int n3, int n4, ref int n5)
        {

        }
    }
}
