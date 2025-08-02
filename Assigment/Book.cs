using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assigment
{
    internal class Book
    {

        public int isbn { get; set; } 
        public string title { get; set; } 

        public string authoer { get; set; }


        public Book(int isbn, string title, string author)
        {
            this.isbn = isbn;
            this.title = title;
            this.authoer = author;
        }







    }
}
