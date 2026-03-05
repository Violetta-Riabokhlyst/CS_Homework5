using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace C__Homework5
{
    class Book
    {
        public string Name { get; set; }

        public Book(string name)
        {
            Name = name;
        }

        public override bool Equals(object b)
        {
            return this.Name.Equals(((Book) b).Name);
        }
    }

    class BookList
    {
        private List<Book> books = new List<Book>();

        public void Add(Book b)
        {
            books.Add(b);
        }

        public void Remove(Book b)
        {
            books.Remove(b);
        }

        public bool HasBook(Book b)
        {
            return books.Contains(b);
        }
        public Book this[int index]
        {
            get { return books[index]; }
        }
        public static BookList operator +(BookList list, Book b)
        {
            list.Add(b);
            return list;
        }
        public static BookList operator -(BookList list, Book b)
        {
            list.Remove(b);
            return list;
        }

        public void Show()
        {
            foreach (Book b in books)
            {
                Console.WriteLine(b.Name);
            }
        }
    }
        internal class Program
    {
        static void Main(string[] args)
        {
            BookList list = new BookList();

            while (true)
            {
                Console.WriteLine("\n1 - Add book");
                Console.WriteLine("2 - Remove book");
                Console.WriteLine("3 - Show books");
                Console.WriteLine("4 - Exit");

                Console.Write("Choose: ");
                int choice = int.Parse(Console.ReadLine());

                if (choice == 1)
                {
                    Console.Write("Enter book name: ");
                    string name = Console.ReadLine();

                    Book b = new Book(name);
                    list = list + b;
                }
                else if (choice == 2)
                {
                    Console.Write("Enter book name to remove: ");
                    string name = Console.ReadLine();

                    Book b = new Book(name);
                    list = list - b;
                }
                else if (choice == 3)
                {
                    Console.WriteLine("\nBooks in list:");
                    list.Show();
                }
                else if (choice == 4)
                {
                    break;
                }
            }
        }
    }
}
