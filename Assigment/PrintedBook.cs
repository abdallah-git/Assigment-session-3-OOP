using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assigment
{
    internal class PrintedBook : Book 
    {
        public int pagecount { get; set; }


        public PrintedBook(int isbn, string title, string author, int pagecount): base (isbn , title , author )
        {
            this.pagecount = pagecount; 
                 
            
        }



    }
}
