using System;

namespace TP_MODUL5_103022430002
{
    class Program
    {
        static void Main(string[] args)
        {
            HaloGeneric halo = new HaloGeneric();
<<<<<<< HEAD
            halo.SapaUser("Muhammad Rafly Putra Aryaguna");

=======

            
            halo.SapaUser("Muhammad Rafly Putra Aryaguna");


>>>>>>> generic-method
            DataGeneric<string> data = new DataGeneric<string>("103022430002");
            data.PrintData();
        }
    }

    class HaloGeneric
    {
<<<<<<< HEAD
        public void SapaUser<T>(T user)
        {
            Console.WriteLine("Halo user " + user);
=======
        public void SapaUser<T>(T x)
        {
            Console.WriteLine("Halo user " + x);
>>>>>>> generic-method
        }
    }

    class DataGeneric<T>
    {
        private T data;

        public DataGeneric(T data)
        {
            this.data = data;
        }

        public void PrintData()
        {
            Console.WriteLine("Data yang tersimpan adalah: " + data);
        }
    }
<<<<<<< HEAD
}
=======
}
>>>>>>> generic-method
