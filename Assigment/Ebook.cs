using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assigment
{
    internal class Ebook : Book 
    {
       public int filesize { get; set; }



        public Ebook(int isbn, string title, string author,int filesize ) : base(isbn , title , author )
            
        {
            this.filesize = filesize; 
            
        }






    }
}
