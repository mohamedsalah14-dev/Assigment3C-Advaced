using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assigment3C_Advaced
{
    internal delegate string BookDelegate(Books books);
    internal class LibraryEngine
    {
        public static void ProcessBook(List<Books> Blist, BookDelegate fptr)
        { 

        foreach(var b in Blist)
            {
                Console.WriteLine(fptr(b));
            }
        }
        public static void ProcessBook2(List<Books> Blist, Func<Books,string> fptr)
        {

            foreach (var b in Blist)
            {
                Console.WriteLine(fptr(b));
            }
        }
    }
}
