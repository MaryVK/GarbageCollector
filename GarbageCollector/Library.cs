using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GarbageCollector
{
    public class Book2
    {
        public string Name { get; private set; }
        public string Author { get; private set; }
        public int Year { get; private set; }


        public Book2(string author, string name, int year)
        {
            Name = name;
            Author = author;
            Year = year;
        }

        public void ShowInfo()
        {
            Console.WriteLine($"{Author} '{Name}' , {Year}");
        }
    }
    public class Library : IDisposable
    {
        private Book2[] _books;
        private int _count;  // текущее кол-во книг
        private bool isDisposed = false;

        public Library(int capacity = 5)  // сколько изначально книг 
        {
            _books = new Book2[capacity];
            _count = 0;
        }

        public void AddBook (Book2 book)
        {
            for (int i = 0; i < _books.Length; i++)
            {
                if (_books[i] == null)  // свободная ячейка
                {
                    _books[i] = book;
                    _count++;
                    return;
                }
            }
        }

        public void ShowBooks()
        {
            Console.WriteLine("Книги в библиотеке: ");
            for (int i = 0; i < _books.Length; i++)
            {
                _books[i].ShowInfo();
            }
        }

        public void Dispose()
        {
            if (!isDisposed)
            {
                Console.WriteLine("Освобождение памяти...");

                _books = null;
                _count = 0;

                GC.SuppressFinalize(this);
            }
        }

        ~Library()
        {
            Console.WriteLine("Вызван финализатор !");
        }
    }
}
