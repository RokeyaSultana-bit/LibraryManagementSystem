using System;

namespace LibraryManagementSystem
{
   class Program
    {
        static void Main(string[] args)
        {
            Book book1 = new Book(101,"Guns,Germs,and Steel",true,"Jared Diamond");
            Book book2 = new Book(102,"Dopamin Detox",true, "Thibaut Meurisse");
            Magazine magazine1 = new Magazine(010, "Reader's Digest",true,03);

            Console.WriteLine("Library Items:\n");

            book1.DisplayInfo();
            Console.WriteLine();
            
            
            book2.DisplayInfo();
            Console.WriteLine();
            
            magazine1.DisplayInfo();
            Console.WriteLine();

            Console.WriteLine("Borroing 'Guns,Germs,and Steel'\n");
            book1 .IsAvailable = false;
            book1.DisplayInfo();
            Console.WriteLine();
            Console.ReadLine();


        }
    }
}