using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GarbageCollector
{
    class Program
    {
        static void Main(string[] args)
        {

            //    1


            Console.WriteLine("\t\tDISPOSE");

            using (Book book1 = new Book("О дивный новый мир", "Олдос Хаксли", 1931, 352))
            {
                book1.ShowInfo();
            }

            Console.WriteLine("\t\tФИНАЛИЗАТОР");
            CreateBooks();
            GC.Collect();
            GC.WaitForPendingFinalizers();


            //    2

            using (Library lib = new Library(3))
            {
                Console.WriteLine();
                lib.AddBook(new Book2("Габриэль Маркес", "Сто лет одиночества", 1965));
                lib.AddBook(new Book2("Патрик Зюскинд", "Парфюмер", 1985));
                lib.AddBook(new Book2("Герберт Уэллс", "Война миров", 1897));

                lib.ShowBooks();
            }
        }


            //   1
         static void CreateBooks()
        {
            Book b2 = new Book("1984", "Джоржд Оруэлл", 1949, 328);
            Book b3 = new Book("Голодные игры: И вспыхнет пламя", "Сьюзен Коллинз", 2009, 416);

            Console.WriteLine("Метод CreateBooks завершён - объекты потеряли ссылки");
        }
    }
}
