using System;
using System.Collections.Generic;
using System.ComponentModel.Design;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assigment
{
    internal class Empolyee
    {

        private int id;
        private string ? name;
        private  gender g;
        private security s;
        private double salary;
        private Hiring_date hiring_Date; 

    



        public int Id
        {
            get { return id;  }
            set { id = value; } 
        }


        public string Name
        {
            get { return name; }
            set { name = value; }
        }




        public void setfunc (gender g )
        {
            if (g==gender.Male || g == gender . Female )
           
                return; 
            else
                Console.WriteLine("your gender is unvalid "); 

                
            
        }



        public gender GetGender()
        {
            return g; 
        }






        public void setfunc(security s) 
        {
            if (s == security.guest && s == security.Developer && s==security.secretary )
                

                return;
            else
                Console.WriteLine("your permession  is unvalid ");



        }


        public security Getpermession()
        {
            return s;
        }






        public double Salary
        {
            get { return salary; }
            set { salary = value < 0 ? 0 : value; } 
        }















        public override string ToString()
        {
            return $"salary is {salary: C} , id = { id}  , name = {name} , gender = {g} , secuierty = {s} , hiring date = {hiring_Date}"; 
        }
        


             





    }
}
