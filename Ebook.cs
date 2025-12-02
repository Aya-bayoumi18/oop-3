using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOP_3
{
    internal class Ebook : Book
    {
        public int FileSize;

        public Ebook(string title, string author, string isbn, int fileSize) : base(title, author, isbn)
        {
            FileSize = fileSize;
        }

        public override void display()
        {
            base.display();
            Console.WriteLine($"file size is : {FileSize}");
        }
    }
}
