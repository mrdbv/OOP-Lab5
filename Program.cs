using System;
using System.IO;
using System.Collections.Generic;
using System.Diagnostics;

namespace Library
{
    class Program
    {
        const string FilePath = "books.dat";
        static void SaveBooks(Book[] books, string path)
        {
            try
            {
                using (BinaryWriter writer = new BinaryWriter(File.Open(path, FileMode.Create)))
                {
                    foreach (Book b in books)
                    {
                        WriteBook(writer, b);
                    }
                }
                Console.WriteLine("Data recorded in file");
            }
            catch (IOException e)
            {
                Console.WriteLine("File write error: " + e.Message);
            }
        }
        static void AppendBook(Book b, string path)
        {
            try
            {
                using (BinaryWriter writer = new BinaryWriter(File.Open(path, FileMode.Append)))
                {
                    WriteBook(writer, b);
                }
                Console.WriteLine("Record appended to file");
            }
            catch (IOException e)
            {
                Console.WriteLine("File append error: " + e.Message);
            }
        }

        static void WriteBook(BinaryWriter writer, Book b)
        {
            writer.Write(b.LibraryCardNumber);        // int
            writer.Write(b.UserFullName);               // string
            writer.Write(b.IssueDate.ToBinary());         // DateTime -> long 
            writer.Write((int)b.BookGenre);                 // enum -> int
            writer.Write(b.ReturnTime);                       // int
            writer.Write(b.Author);                             // string
            writer.Write(b.Title);                                // string
            writer.Write(b.PublicationYear);                        // int
            writer.Write(b.PublisherName);                             // string
            writer.Write(b.Price);                                       // double
        }

        static Book[] LoadBooks(string path)
        {
            List<Book> result = new List<Book>();

            try
            {
                using (BinaryReader reader = new BinaryReader(File.Open(path, FileMode.Open)))
                {
                    while (reader.PeekChar() > -1)
                    {
                        int libraryCardNumber = reader.ReadInt32();
                        string userFullName = reader.ReadString();
                        DateTime issueDate = DateTime.FromBinary(reader.ReadInt64()); // зворотне до ToBinary()
                        Genre bookGenre = (Genre)reader.ReadInt32();                   // зворотне до (int)
                        int returnTime = reader.ReadInt32();
                        string author = reader.ReadString();
                        string title = reader.ReadString();
                        int publicationYear = reader.ReadInt32();
                        string publisherName = reader.ReadString();
                        double price = reader.ReadDouble();
                        Book b = new Book(libraryCardNumber, userFullName, issueDate,
                            bookGenre, returnTime, author, title, publicationYear,
                            publisherName, price);

                        result.Add(b);
                    }
                }
            }
            catch (IOException e)
            {
                Console.WriteLine("File read error: " + e.Message);
            }
            return result.ToArray();
        }
        static void SearchByCardNumber(Book[] books, int number)
        {
            bool found = false;
            foreach (Book b in books)
            {
                if (b.LibraryCardNumber == number)
                {
                    b.Information();
                    found = true;
                }
            }
            if (!found) Console.WriteLine("Not found");
        }

        static void SearchByAuthor(Book[] books, string author)
        {
            bool found = false;
            foreach (Book b in books)
            {
                if (b.Author.Equals(author, StringComparison.OrdinalIgnoreCase))
                {
                    b.Information();
                    found = true;
                }
            }
            if (!found) Console.WriteLine("Not found");
        }

        static void SearchByPublisher(Book[] books, string publisher)
        {
            bool found = false;
            foreach (Book b in books)
            {
                if (b.PublisherName.Equals(publisher, StringComparison.OrdinalIgnoreCase))
                {
                    b.Information();
                    found = true;
                }
            }
            if (!found) Console.WriteLine("Not found");
        }

        static void Main()
        {
            Book b1 = ReadBookFromConsole();
            b1.Information();

            Book[] books = { b1 };
            SaveBooks(books, FilePath);
            bool running = true;
            while (running)
            {
                Console.WriteLine("\n--- Menu ---");
                Console.WriteLine("1 - Show all records from file");
                Console.WriteLine("2 - Append a new book");
                Console.WriteLine("3 - Search by library card number");
                Console.WriteLine("4 - Search by author");
                Console.WriteLine("5 - Search by publisher name");
                Console.WriteLine("0 - Exit");
                Console.Write("Your choice: ");

                string choice = Console.ReadLine();
                Book[] loaded;

                switch (choice)
                {
                    case "1":
                        loaded = LoadBooks(FilePath);
                        Console.WriteLine("\nЗчитано з файлу:");
                        foreach (Book b in loaded)
                        {
                            b.Information();
                        }
                        break;

                    case "2":
                        Book newBook = ReadBookFromConsole();
                        AppendBook(newBook, FilePath);
                        break;

                    case "3":
                        loaded = LoadBooks(FilePath);
                        Console.Write("Enter library card number: ");
                        if (int.TryParse(Console.ReadLine(), out int cardNumber))
                        {
                            SearchByCardNumber(loaded, cardNumber);
                        }
                        else
                        {
                            Console.WriteLine("Invalid number");
                        }
                        break;

                    case "4":
                        loaded = LoadBooks(FilePath);
                        Console.Write("Enter author: ");
                        string author = Console.ReadLine();
                        SearchByAuthor(loaded, author);
                        break;

                    case "5":
                        loaded = LoadBooks(FilePath);
                        Console.Write("Enter publisher name: ");
                        string publisher = Console.ReadLine();
                        SearchByPublisher(loaded, publisher);
                        break;

                    case "0":
                        running = false;
                        break;

                    default:
                        Console.WriteLine("Unknown option, try again");
                        break;
                }
            }
        }

        static Book ReadBookFromConsole()
        {

            int libraryCardNumber = 0;
            string userFullName = "";
            DateTime issueDate = DateTime.Now;
            Genre bookGenre = Genre.Novel;
            int returnTime = 0;
            string author = "";
            string title = "";
            int publicationYear = 0;
            string publisherName = "";
            double price = 0;
            try
            {
                
            

            Console.Write("Number of ticket :");
            libraryCardNumber = int.Parse(Console.ReadLine());

            Console.Write("Full name :");
            userFullName = Console.ReadLine();

            Console.WriteLine("issue date : (day,month.year)");
            issueDate = DateTime.Parse(Console.ReadLine());

            Console.Write("Book genre :(0 -Novel, 1-Scifi, 2-Fiction, 3-Science, 4-Detective, 5-History, 6-Biography)");
            bookGenre =  (Genre)int.Parse(Console.ReadLine());

            Console.Write("Author :");
            author = Console.ReadLine();

            Console.Write("Book name :");
            title = Console.ReadLine();

            Console.Write("Publication year :");
            publicationYear = int.Parse(Console.ReadLine());

            Console.Write("Return time :");
            returnTime = int.Parse(Console.ReadLine());

            Console.Write("Publisher name :");
            publisherName = Console.ReadLine();

            Console.Write("Price :");
            price = double.Parse(Console.ReadLine());
            }
            catch (FormatException e)
            {
                Console.WriteLine("Error :", e.Message);
            }
            finally
            {
                Console.WriteLine("Reading good!");
            }
            return new Book (libraryCardNumber, userFullName, issueDate, bookGenre,
        returnTime, author, title, publicationYear, publisherName, price);

        }
    }
}