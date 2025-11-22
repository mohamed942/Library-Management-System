namespace Domain;
public class Book
{
    public string? Title { get; set; }
    public string? ISBN { get; set; }
    public string? Author { get; set; }
    public string? Publisher { get; set; }
    public int year { get; set; }
    public List<string> tags { get; set; }
    public List<BookCopy> Copies { get; set; }

    public Book() 
    {
       
    }
    public Book(string title, string isbn, string author, string publisher
        , int year, List<string> tags, List<BookCopy> copies)
    {
        Title = title;
        ISBN = isbn;
        Author = author;
        Publisher = publisher;
        this.year = year;
        this.tags = tags;
        Copies = copies;
    }

    public void AddCopy(BookCopy copy)
    {
        Copies.Add(copy);
    }

    public void RemoveCopy(BookCopy copy)
    {
        Copies.Remove(copy);
    }
    public List<BookCopy> GetAvailableCopies() => Copies.Where(c => c.Status == BookStatus.Available).ToList(); // <BookCopy>

    public bool IsAvailable() => Copies.Any(c => c.Status == BookStatus.Available);
}
public class BookCopy
{
    public int CopyId { get; set; }
    public Book? Book { get; set; }
    public BookStatus Status { get; set; }

    public BookCopy(int copyId, Book book, BookStatus status)
    {
        CopyId = copyId;
        Book = book;
        Status = status;
    }

    public void MarkLost() => Status = BookStatus.Lost;
    public void MarkBorrowed() => Status = BookStatus.Borrowed;
    public void MarkReturned() => Status = BookStatus.Available;
    
}

public enum BookStatus
{
    Available,
    Reserved,
    Borrowed,
    Lost
}


