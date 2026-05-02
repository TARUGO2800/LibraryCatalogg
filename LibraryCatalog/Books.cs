using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LibraryCatalog.Models
{
    public class Book
    {

        private int yearPublished;
        private int copiesAvailable;

        public string ISBN { get; set; }
        public string Title { get; set; }
        public string Author { get; set; }

        public int YearPublished
        {
            get { return yearPublished; }
            set
            {
                if (value < 1450 || value > DateTime.Now.Year)
                    yearPublished = 1450;
                else
                    yearPublished = value;
            }
        }

        public int CopiesAvailable
        {
            get { return copiesAvailable; }
            set
            {
                if (value < 0)
                    copiesAvailable = 0;
                else
                    copiesAvailable = value;
            }
        }

        public Book()
        {
            ISBN = "000-0000000000";
            Title = "Untitled";
            Author = "Unknown";
            YearPublished = 1450;
            CopiesAvailable = 0;
        }

        public Book(string isbn, string title, string author)
        {
            ISBN = isbn;
            Title = title;
            Author = author;
            YearPublished = 1450;
            CopiesAvailable = 0;
        }

        public Book(string isbn, string title, string author, int year, int copies)
        {
            ISBN = isbn;
            Title = title;
            Author = author;
            YearPublished = year;
            CopiesAvailable = copies;
        }

        public string GetDetails()
        {
            return $"ISBN: {ISBN}\r\nTitle: {Title}\r\nAuthor: {Author}\r\nYear: {YearPublished}\r\nCopies: {CopiesAvailable}";
        }

        public bool BorrowCopy()
        {
            if (CopiesAvailable > 0)
            {
                CopiesAvailable--;
                return true;
            }
            return false;
        }

        public bool ReturnCopy()
        {
            CopiesAvailable++;
            return true;
        }
    }
}
