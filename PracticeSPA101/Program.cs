
using PracticeSPA101.Models;

namespace PracticeSPA101
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //Task 2.
            //Book class: Name, Author, PageCount (private set)
            //PageCount< 1 olarsa exception atılsın
            //Library class: List<Book> saxlasın
            //AddBook() — eyni adlı kitab varsa əlavə etməsin
            //FindBookByAuthor() — dövrlə yazılsın
            //Main: 5 kitab əlavə et, müəllifə görə axtar.

            List<Book> kitablar = new List<Book>
            {
                new Book("Cinayət və Cəza", "Fyodor Dostoyevski", 672),
                new Book("Səfillər", "Corc Oruell", 1463),
                new Book("Əli və Nino", "Corc Oruell", 320),
                new Book("1984", "Corc Oruell", 328),
                new Book("Ustad və Marqarita", "Mixail Bulqakov", 480),
                new Book("Kürk Mantolu Madonna", "Sabahattin Ali", 160)
            };
           
            //kitabxana.FindBookByAuthor("Sabahattin Ali");
            try
            {
                Library kitabxana = new Library();
                kitabxana.books = kitablar;
                Book book = new Book("Ustad və Marqarita", "Mixail Bulqakov", 480);
                kitabxana.AddBook(book);
            }
            catch(Exception ex)
            {
                Console.WriteLine(ex.Message);
            }
            
        }
    }
}
