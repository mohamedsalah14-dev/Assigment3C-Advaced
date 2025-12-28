using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assigment3C_Advaced
{
    internal static class BookFunction
    {
        public static string GetTittle(Books Book)
        { 
        if(Book is not null)
            {
                return $"Tittle ={Book.Tittle}";
            }
            return "Not Found";
        }
        public static string GetAuthors(Books Book)
        {
            if (Book is not null)
            {
                return $"Authors={string.Join(',', Book.Authors)}";
            }
            return "Not Found";
        }
        public static string GetPrice(Books Book)
        {
            if (Book is not null)
            {
                return $"Price ={Book.Price:C}";
            }
            return "Not Found";
        }

    }
}
