using System;

namespace Library
{
    public enum Genre
    {
        Novel,
        Scifi,
        Fiction,
        Science,
        Detective,
        History,
        Biography
    }
    public struct Book
    {
        public int LibraryCardNumber { get; set; }   
        public string UserFullName { get; set; }     
        public DateTime IssueDate { get; set; }        
        public Genre BookGenre { get; set; }          
        public int ReturnTime { get; set; }            
        public string Author { get; set; }               
        public string Title { get; set; }                  
        public int PublicationYear { get; set; }          
        public string PublisherName { get; set; }          
        public double Price { get; set; }                       
        public Book(int libraryCardNumber, string userFullName, DateTime issueDate,
            Genre bookGenre, int returnTime, string author, string title, int publicationYear,
            string publisherName, double price)
        {
            LibraryCardNumber = 0;
            UserFullName = "";
            IssueDate = DateTime.Now;
            BookGenre = Genre.Novel;
            ReturnTime = 0;
            Author = "";
            Title = "";
            PublicationYear = 0;
            PublisherName = "";
            Price = 0;

            try
            {
                if (price < 0)
                {
                    throw new ArgumentException("Price can't be negative. It will be 0");
                }
                LibraryCardNumber = libraryCardNumber;
                UserFullName = userFullName;
                IssueDate = issueDate;
                BookGenre = bookGenre;
                ReturnTime = returnTime;
                Author = author;
                Title = title;
                PublicationYear = publicationYear;
                PublisherName = publisherName;
                Price = price;
            }
            catch (ArgumentException e)
            {
                Console.WriteLine("Error, " + e.Message);
            }
            finally
            {
                // Виконується завжди - і при успіху, і при помилці.
                Console.WriteLine("Constructor worked perfectly");
            }
        }

        public void Information()
        {
            Console.WriteLine($"Ticket number : {LibraryCardNumber}, Member : {UserFullName}");
            Console.WriteLine($"Book : {Title}, Author: {Author} Genre : {BookGenre}");
            Console.WriteLine($"Price : {Price}, Publisher Name : {PublisherName}, Publication year : {PublicationYear} ");
            Console.WriteLine($"Given : {IssueDate}, for : {ReturnTime}");
        }
    }
}