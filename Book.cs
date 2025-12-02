using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOP_3
{
    internal class Book
    {
        public string Title { get; set; }
        public string Author { get; set; }
        public string ISBN { get; set; }

        public Book (string title, string author , string isbn)
        {
            Title = title;
            Author = author;
            ISBN = isbn;
        }

        public virtual void display()
        {
            Console.WriteLine($"title is : {Title}\nauthor is : {Author}\nISBN is : {ISBN}");
        }

    }
}
