using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Net.Mime.MediaTypeNames;

namespace Assigment
{

  //2.Develop a Class to represent the Hiring Date Data:
    //Consisting of fields to hold the day, month and Years.

    internal class Hiring_date
    {


        private int day;
        private int month;
        private int year;

        public int Day
        {
            get { return day; }
            set
            {
                if (value >= 1 && value <= 31)
                    day = value;
                else
                    Console.WriteLine("in valid ");
            }
        }

        public int Month
        {
            get { return month; }
            set
            {
                if (value >= 1 && value <= 12)
                    month = value;
                else
                    Console.WriteLine("in valid ");
            }
        }

        public int Year
        {
            get { return year; }
            set
            {
                if (value >= 1900 && value <= DateTime.Now.Year)
                    year = value;
                else
                    Console.WriteLine("in valid ");






            }
        }
    }
}
