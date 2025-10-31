using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PracticeSPA101.Models
{
    internal class Library
    {
        public List<Book>books=new List<Book>();
        public Library()
        {
           
        }
        public void AddBook(Book book)
        {
            foreach(var kitab in books)
            {
                if (kitab.Name==book.Name)
                {
                    throw new Exception("Bu adda kitab artiq var");
                }
            }
            books.Add(book);
        }
        public void FindBookByAuthor(string authorName)
        {
            foreach(var kitab in books)
            {
                if (kitab.Author == authorName)
                {
                    Console.WriteLine(kitab.Name);
                }
     
            }
        }
    }
}
