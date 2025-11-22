using System;
using System.Collections.Generic;
using System.Text;

namespace Domain
{
    public class Catalog
    {
        public Dictionary<string, Book> Books { get; set; } = new Dictionary<string, Book>(); // C# 9.0 and later>
       
        public void AddBook(Book book)
        {
            if (book.ISBN != null && !Books.ContainsKey(book.ISBN))
            {
                Books[book.ISBN] = book;
            }
        }
        public void RemoveBook(Book book) 
        {
            if (book.ISBN != null && Books.ContainsKey(book.ISBN))
            {
                Books.Remove(book.ISBN);
            }
        }

        public Book? SearchByISBN(string isbn)
        {
            Books.TryGetValue(isbn, out var book);
            return book;
        }

        public override string ToString()
        {
            StringBuilder sb = new StringBuilder();
            foreach (var book in Books.Values)
            {
                sb.AppendLine($"Title: {book.Title}, Author: {book.Author}, ISBN: {book.ISBN}");
            }
            return sb.ToString();
        }

    }
}
