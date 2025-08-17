namespace Task2
{
    class Book
    {
        string title;
        string author;
        string isbn;
        bool availability;

        public Book(string Title, string Author, string Isbn, bool Availability = true)
        {
            this.Title = Title;
            this.Author = Author;
            this.Isbn = Isbn;
            this.Availability = Availability;
        }
        public string Title { get => title; set => title = value; }
        public string Author { get => author; set => author = value; }
        public string Isbn { get => isbn; set => isbn = value; }
        public bool Availability { get => availability; set => availability = value; }

    }
    class Library
    {
        public List<Book> books;
        public Library()
        {
            books = new List<Book>();
        }
        public void AddBook(Book book)
        {
            books.Add(book);
        }
        public void SearchBook()
        {
            Console.WriteLine("1:search with title\n2:search with author");
            int choice = Convert.ToInt32(Console.ReadLine());
            switch (choice)
            {

                case 1:
                    Console.WriteLine("enter title: ");
                    string T = Console.ReadLine();
                    foreach (var book in books)
                    {
                        if (book.Title.Contains(T) && book.Availability)
                        {
                            Console.WriteLine($"The book titled '{T}' is available.");
                            return;
                        }

                    }
                    Console.WriteLine("the book isn't available");
                    break;
                case 2:
                    Console.WriteLine("enter Author: ");
                    string A = Console.ReadLine();
                    foreach (var book in books)
                    {
                        if (book.Author.Contains(A) && book.Availability)
                        {
                            Console.WriteLine($"The book author '{A}' is available.");
                            return;
                        }

                    }
                    Console.WriteLine("the book isn't available");
                    break;
            }

        }
        public void BorrowBook(string T)
        {
            foreach (var book in books)
            {
                if (book.Title.Contains(T) && book.Availability)
                {
                    Console.WriteLine($"The book titled '{T}' has been borrowed successfully.");
                    book.Availability = false;
                    return;
                }

            }
            Console.WriteLine("the book isn't available");
        }
        public void ReturnBook(string T)
        {
            foreach (var book in books)
            {
                if (book.Title.Contains(T) && !book.Availability)
                {
                    Console.WriteLine($"The book titled '{T}' has been successfully returned.");
                    book.Availability = false;
                    return;
                }

            }
            Console.WriteLine("This book is not borrowed");
        }

    }
    internal class Task2
    {

        static void Main(string[] args)
        {
            Library library = new Library();
            // Adding books to the library
            library.AddBook(new Book("The Great Gatsby", "F. Scott Fitzgerald", "9780743273565"));
            library.AddBook(new Book("To Kill a Mockingbird", "Harper Lee", "9780061120084"));
            library.AddBook(new Book("1984", "George Orwell", "9780451524935"));

            // Searching and borrowing books
            Console.WriteLine("Searching and borrowing books...");
            library.BorrowBook("Gatsby");
            library.BorrowBook("1984");
            library.BorrowBook("Harry Potter"); // This book is not in the library

            // Returning books
            Console.WriteLine("\nReturning books...");
            library.ReturnBook("Gatsby");
            library.ReturnBook("Harry Potter"); // This book is not borrowed

            Console.ReadLine();

        }
    }
}
