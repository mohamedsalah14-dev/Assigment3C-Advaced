namespace Assigment3C_Advaced
{
    internal class Program
    {
        static void Main(string[] args)
        {
           List<Books> books = new List<Books>
           { 
               new Books("25031300","C#",new[]{"join","Karim" },102m,new DateTime(2003,2,10)),
            new Books("205151205","C++",new[]{"join","Omar" },10025m,new DateTime(2003,5,30)),
             new Books("051515","Java",new[]{"join","Anas" },10254m,new DateTime(2005,10,10)),
           };
            //BookDelegate bookDelegate0 = BookFunction.GetTittle;
            //BookDelegate bookDelegate1 = BookFunction.GetAuthors;
            //BookDelegate bookDelegate2 = BookFunction.GetPrice;
            //string Author=   bookDelegate0.Invoke(new Books("25031300", "C#", new[] { "join", "Karim" }, 102m, new DateTime(2003, 2, 10)));
            //Console.WriteLine(Author);
            Func<Books, string> func = BookFunction.GetTittle;
            LibraryEngine.ProcessBook2(books, func);

        }
    }
}
