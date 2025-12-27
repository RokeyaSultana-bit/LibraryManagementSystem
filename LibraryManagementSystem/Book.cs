using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LibraryManagementSystem
{
    class Book : LibraryItem

    {
        public string Author { get; set;  }

        public Book (int itemid, string title,bool isAvailable, string author)
           : base(itemid, title, isAvailable)

        { Author = author; }

        public override void DisplayInfo()
        {
            base.DisplayInfo();
            Console.WriteLine($"Author ={Author}");
        }
    }
}
