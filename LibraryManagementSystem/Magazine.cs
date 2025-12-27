using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LibraryManagementSystem
{
     class Magazine : LibraryItem
    {
        public int IssueNumber { get; set; }

        public Magazine(int itemid, string title, bool isAvailable, int issueNumber)
            : base(itemid, title, isAvailable)
           { IssueNumber = issueNumber; }

        public override void DisplayInfo()
        {
             base.DisplayInfo();
            Console.WriteLine($"IssueNumber = {IssueNumber}");
        }
    
    }
}
