using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GarbageCollector
{

    public class Book : IDisposable
    {
        public string Name { get; private set; }
        public string Author { get; private set; }
        public int Year { get; private set; }
        public int Sheets { get; private set; }


        private bool isDisposed = false;
        public Book(string name, string author, int year, int sheets)
        {
            Name = name;
            Author = author;
            Year = year;
            Sheets = sheets;

            Console.WriteLine($"Создан объект Book: {Name}");

        }


        public void ShowInfo()
        {
            Console.WriteLine($"Название книги: { Name }");
            Console.WriteLine($"Автор: {Author}");
            Console.WriteLine($"Год написания: {Year}");
            Console.WriteLine($"Кол-во страниц: {Sheets}");
        }

        public void Dispose()
        {
            if (!isDisposed)
            {
                Console.WriteLine("Метод Dispose() ");
                isDisposed = true;

                GC.SuppressFinalize(this);
            }
            
        }

        ~Book()
        {
            Console.WriteLine("Вызван финализатор !");
        }

    }
}
