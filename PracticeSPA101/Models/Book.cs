using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;

namespace PracticeSPA101.Models
{
    internal class Book
    {
        public string Name { get; set; }
        public string Author { get; set; }
        private int _pageCount;
        public int PageCount {
            get
            {
                return _pageCount;
            }
            set
            {
                if (value < 1)
                {
                    throw new Exception("kitabin sehifesinin sayi 1den kicik ola bilmez");
                }
                else
                {
                    _pageCount = value;
                }
            }
        }
        public Book()
        {

        }
        public Book(string name, string author, int pageCount)
        {
            Name = name;
            Author = author;
            PageCount = pageCount;
        }
    }
}
