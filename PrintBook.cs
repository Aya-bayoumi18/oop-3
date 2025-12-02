using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOP_3
{
    internal class PrintBook : Book
    {
        public int PageCount {  get; set; }

        public PrintBook (string title , string author , string isbn , int page_count ) : base (title, author, isbn)
        {
            PageCount = page_count;
        }

        public override void display()
        {
            base.display();
            Console.WriteLine($"page count is {PageCount}");
        }
    }
}
