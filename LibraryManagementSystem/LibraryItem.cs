using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LibraryManagementSystem
{
    class LibraryItem
    {
        public int ItemId { get; set; }
        public string Title { get; set; }
        public  bool IsAvailable { get; set; }


        public LibraryItem(int itemid, string title, bool isAvailable)
        {
            ItemId = itemid;
            Title = title;
            IsAvailable = isAvailable;
        }

        public virtual void DisplayInfo()
        {
            Console.WriteLine($"ID = {ItemId }");
            Console.WriteLine($"Title = {Title}");
            Console.WriteLine($"IsAvailable = {IsAvailable}");
        }
        
        
    }
}
