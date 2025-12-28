using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assigment3C_Advaced
{
    internal class Books
    {
    

        public string ISBN { get; set; }
        public string Tittle { get; set; }
        public string[] Authors { get; set; }
        public decimal Price { get; set; }
        public DateTime PublicationDate { get; set; }
        public Books(string iSBN, string tittle, string[] authors, decimal price, DateTime publicationDate)
        {
            ISBN = iSBN;
            Tittle = tittle;
            Authors = authors;
            Price = price;
            PublicationDate = publicationDate;
        }
        public override string ToString()
        {
            return $"ISBN={ISBN},Price={Price:C},Tittle={Tittle},PublicationDate={PublicationDate.ToShortDateString},Authors={string.Join(',', Authors)}";
        }



    }
}
