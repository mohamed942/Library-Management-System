// See https://aka.ms/new-console-template for more information

using Domain;
using System;
using System.Collections.Generic;
using System.Linq;



#region DataBase


// Sample Books and Copies

Book book = new Book(title: "The Lord of the Rings", author: "J.R.R. Tolkien"
    , publisher: "Allen & Unwin", year: 1954,isbn: "0-395-19395-8",tags: ["Fantasy", "Adventure", "High fantasy"]);
BookCopy bookCopy = new BookCopy(1, book, BookStatus.Available);

book.AddCopy(bookCopy);

Book book2 = new Book(title: "The Silmarillion", author: "gandalf"
    , publisher: "Allen & Unwin", year: 1950, isbn: "0-395-19395-9", tags: ["Fantasy", "Adventure", "High fantasy"]);
BookCopy bookCopy2 = new BookCopy(2, book, BookStatus.Available);

book2.AddCopy(bookCopy2);

// Catalog

Catalog catalog = new Catalog();
catalog.AddBook(book);
catalog.AddBook(book2);
var search = catalog.SearchByISBN("0-395-19395-8");
//Console.WriteLine(search);

//foreach (var item in catalog.Books)
//{
//    Console.WriteLine($"==> {item.Value.Title} {item.Value.ISBN} {item.Value.Author} {item.Value.Publisher} {item.Value.year} ");
//}


// Member
StudentMember student = new (1, "John Doe", "123 Main St", "123-456-7890",5);

// BorrowRecord

BorrowRecord borrowRecord = new BorrowRecord(1, student, bookCopy, DateTime.Now, DateTime.Now.AddDays(14));

student.AddBorrowRecord(borrowRecord);

//Console.WriteLine(student);


// add library
var library = new Library();
library.RegisterMember(student);
library.Catalog = catalog;


#endregion

// Display the title centered on screen
Title("Library Management System");





void Title(string title)
{
    int padding = 4;
    int winW;
    int winH;
    try
    {
        winW = Console.WindowWidth;
        winH = Console.WindowHeight;
    }


    catch
    {
        // If console properties unavailable (redirected), fall back to defaults
        winW = 80;
        winH = 25;
    }
    

    
    try
    {
        winW = Console.WindowWidth;
        winH = Console.WindowHeight;
    }
    catch
    {
        // If console properties unavailable (redirected), fall back to defaults
        winW = 80;
        winH = 25;
    }

    int innerWidth = Math.Max((title?.Length ?? 0) + padding * 2, 30);
    // Ensure the box fits the console width
    innerWidth = Math.Min(innerWidth, Math.Max(10, winW - 4));

    string horizontal = new string('═', innerWidth);
    var borderColor = ConsoleColor.Cyan;
    var titleColor = ConsoleColor.Yellow;
    var background = ConsoleColor.Cyan;

    int boxHeight = 5; // top border, blank, title, blank, bottom border
    int topPadding = Math.Max(0, (winH - boxHeight) / 2);
    int leftPadding = Math.Max(0, (winW - (innerWidth + 2)) / 2); // +2 for vertical borders

    var origFg = Console.ForegroundColor;
    var origBg = Console.BackgroundColor;

    // Vertical centering
    for (int i = 0; i < topPadding; i++) Console.WriteLine();

    // Helper to write a box line with left margin
    void WriteBoxLine(string content, ConsoleColor fg, ConsoleColor bg)
    {
        // leading spaces (default colors)
        Console.ForegroundColor = origFg;
        Console.BackgroundColor = origBg;
        Console.Write(new string(' ', leftPadding));

        // box content with chosen colors
        Console.ForegroundColor = fg;
        Console.BackgroundColor = bg;
        Console.Write(content);

        // reset to defaults for newline so trailing area isn't colored
        Console.ForegroundColor = origFg;
        Console.BackgroundColor = origBg;
        Console.WriteLine();
    }

    // Top border
    WriteBoxLine($"╔{horizontal}╗", borderColor, background);

    // Empty padding line
    WriteBoxLine($"║{new string(' ', innerWidth)}║", borderColor, background);

    // Title line (centered). If title too long, truncate.
    var displayTitle = title ?? string.Empty;
    if (displayTitle.Length > innerWidth) displayTitle = displayTitle.Substring(0, innerWidth);
    int leftPadForTitle = (innerWidth - displayTitle.Length) / 2;
    string titleLine = "║" + new string(' ', leftPadForTitle) + displayTitle + new string(' ', innerWidth - leftPadForTitle - displayTitle.Length) + "║";
    WriteBoxLine(titleLine, titleColor, background);

    // Empty padding line
    WriteBoxLine($"║{new string(' ', innerWidth)}║", borderColor, background);

    // Bottom border
    WriteBoxLine($"╚{horizontal}╝", borderColor, background);

    // Reset colors and leave cursor after box
    Console.ForegroundColor = origFg;
    Console.BackgroundColor = origBg;
}





string Menu()
{
    var options = new List<string> { "Admin", "Student", "Exit" };
    int selected = 0;
    Console.CursorVisible = false;

    while (true)
    {
        int winW;
        try { winW = Console.WindowWidth; } catch { winW = 80; }

        // Leave one blank line before menu
        Console.WriteLine();

        for (int i = 0; i < options.Count; i++)
        {
            string text = $"> {options[i]} ";
            int leftPad = Math.Max(0, (winW - text.Length) / 2);

            Console.Write(new string(' ', leftPad));

            if (i == selected)
            {
                Console.BackgroundColor = ConsoleColor.DarkYellow;
                Console.ForegroundColor = ConsoleColor.Black;
                Console.Write(text);
                Console.ResetColor();
            }
            else
            {
                Console.ForegroundColor = ConsoleColor.Cyan;
                Console.Write(text);
                Console.ResetColor();
            }

            Console.WriteLine();
        }

        // Instructions
        Console.WriteLine();
        Console.ForegroundColor = ConsoleColor.DarkGray;
        Console.WriteLine("Use Up/Down arrows to move, Enter to select.");
        Console.ResetColor();

        var key = Console.ReadKey(true);
        if (key.Key == ConsoleKey.UpArrow)
        {
            selected = (selected - 1 + options.Count) % options.Count;
        }
        else if (key.Key == ConsoleKey.DownArrow)
        {
            selected = (selected + 1) % options.Count;
        }
        else if (key.Key == ConsoleKey.Enter)
        {
            Console.CursorVisible = true;
            return options[selected];
        }

        // Move the cursor up to redraw the menu in place
        int linesToMoveUp = options.Count + 3; // options + blanks + instruction
        if (Console.CursorTop - linesToMoveUp >= 0)
            Console.SetCursorPosition(0, Console.CursorTop - linesToMoveUp);
        else
            Console.SetCursorPosition(0, 0);
    }
}

var choice = Menu();

// Remove the menu from the screen
Console.Clear();

// Show title again and then the chosen screen
Title("Library Management System");

void DrawAdminScreen()
{
    var options = new List<string>
    {
        "Add Book",
        "List Books",
        "List Borrowed",
        "Remove Book",
        "Register Member",
        "Borrow Book",
        "Return Book",
        "Back"
    };

    int selected = 0;
    Console.CursorVisible = false;

    while (true)
    {
        Console.Clear();
        Title("Admin Dashboard");
        Console.WriteLine();

        for (int i = 0; i < options.Count; i++)
        {
            string text = $"> {options[i]} ";
            if (i == selected)
            {
                Console.BackgroundColor = ConsoleColor.DarkYellow;
                Console.ForegroundColor = ConsoleColor.Black;
                Console.WriteLine(text);
                Console.ResetColor();
            }
            else
            {
                Console.ForegroundColor = ConsoleColor.Cyan;
                Console.WriteLine(text);
                Console.ResetColor();
            }
        }

        var key = Console.ReadKey(true);
        if (key.Key == ConsoleKey.UpArrow)
        {
            selected = (selected - 1 + options.Count) % options.Count;
        }
        else if (key.Key == ConsoleKey.DownArrow)
        {
            selected = (selected + 1) % options.Count;
        }
        else if (key.Key == ConsoleKey.Enter)
        {
            Console.CursorVisible = true;
            var choiceAdmin = options[selected];
            Console.Clear();
            Title("Admin - " + choiceAdmin);

            switch (choiceAdmin)
            {
                case "Add Book":
                    AddBookInteractive();
                    break;
                case "List Books":
                    ListBooksInteractive();
                    break;
                case "Remove Book":
                    RemoveBookInteractive();
                    break;
                case "List Borrowed":
                    ListBorrowedInteractive();
                    break;
                case "Register Member":
                    RegisterMemberInteractive();
                    break;
                case "Borrow Book":
                    BorrowBookInteractive();
                    break;
                case "Return Book":
                    ReturnBookInteractive();
                    break;
                case "Back":
                    Console.CursorVisible = true;
                    return; // go back to main
            }

            Console.WriteLine();
            Console.ForegroundColor = ConsoleColor.DarkGray;
            Console.WriteLine("Action complete. Press any key to return to admin menu...");
            Console.ResetColor();
            Console.ReadKey(true);
            Console.CursorVisible = false;
        }
    }
}

void ListBorrowedInteractive()
{
    Console.Clear();
    Title("Borrow Records");
    Console.WriteLine();

    var records = library.BorrowRecords ?? new List<BorrowRecord>();
    if (records.Count == 0)
    {
        Console.ForegroundColor = ConsoleColor.DarkGray;
        Console.WriteLine("No borrow records.");
        Console.ResetColor();
        Console.WriteLine("Press any key to return...");
        Console.ReadKey(true);
        return;
    }

    Console.ForegroundColor = ConsoleColor.Yellow;
    Console.WriteLine("Active Borrow Records:");
    Console.ResetColor();

    foreach (var r in records)
    {
        var borrower = r.Member?.Name ?? "Unknown";
        var borrowerId = r.Member?.MemberId.ToString() ?? "?";
        var isbn = r.BookCopy?.Book?.ISBN ?? "?";
        var title = r.BookCopy?.Book?.Title ?? "Unknown";
        var copyId = r.BookCopy?.CopyId ?? 0;
        var due = r.DueDate.ToShortDateString();
        var returned = r.ReturnDate.HasValue ? r.ReturnDate.Value.ToShortDateString() : "Not returned";

        Console.ForegroundColor = ConsoleColor.Cyan;
        Console.WriteLine($"Record #{r.BorrowRecordId}: {title} ({isbn}) - Copy {copyId}");
        Console.ResetColor();
        Console.WriteLine($"  Borrower: {borrower} (ID: {borrowerId})");
        Console.WriteLine($"  Borrowed: {r.BorrowDate.ToShortDateString()} | Due: {due} | Returned: {returned}");
        Console.WriteLine();
    }

    Console.ForegroundColor = ConsoleColor.DarkGray;
    Console.WriteLine("Press any key to return...");
    Console.ResetColor();
    Console.ReadKey(true);
}

void AddBookInteractive()
{
    // Show list of books plus an option to add a new one
    while (true)
    {
        var books = library.Catalog?.Books.Values.ToList() ?? new List<Book>();
        int selected = 0; // 0 -> Add New Book, 1..n -> existing books
        Console.CursorVisible = false;

        while (true)
        {
            Console.Clear();
            Title("Add Book - Catalog");
            Console.WriteLine();

            // Option to add new
            if (selected == 0)
            {
                Console.BackgroundColor = ConsoleColor.DarkGreen;
                Console.ForegroundColor = ConsoleColor.White;
                Console.WriteLine("> Add New Book");
                Console.ResetColor();
            }
            else
            {
                Console.ForegroundColor = ConsoleColor.Cyan;
                Console.WriteLine("  Add New Book");
                Console.ResetColor();
            }

            // list existing books
            for (int i = 0; i < books.Count; i++)
            {
                var idx = i + 1;
                var b = books[i];
                if (selected == idx)
                {
                    Console.BackgroundColor = ConsoleColor.DarkYellow;
                    Console.ForegroundColor = ConsoleColor.Black;
                    Console.WriteLine($"> {b.Title} ({b.ISBN})");
                    Console.ResetColor();
                }
                else
                {
                    Console.ForegroundColor = ConsoleColor.Cyan;
                    Console.WriteLine($"  {b.Title} ({b.ISBN})");
                    Console.ResetColor();
                }
            }

            Console.WriteLine();
            Console.ForegroundColor = ConsoleColor.DarkGray;
            Console.WriteLine("Use Up/Down to navigate, Enter to select, Esc to return.");
            Console.ResetColor();

            var key = Console.ReadKey(true);
            if (key.Key == ConsoleKey.UpArrow)
            {
                selected = (selected - 1 + (books.Count + 1)) % (books.Count + 1);
            }
            else if (key.Key == ConsoleKey.DownArrow)
            {
                selected = (selected + 1) % (books.Count + 1);
            }
            else if (key.Key == ConsoleKey.Escape)
            {
                Console.CursorVisible = true;
                return; // back to admin menu
            }
            else if (key.Key == ConsoleKey.Enter)
            {
                // Add new book
                if (selected == 0)
                {
                    Console.Clear();
                    Title("Add New Book");
                    Console.WriteLine();
                    Console.Write("Title: ");
                    var title = Console.ReadLine() ?? string.Empty;
                    Console.Write("ISBN: ");
                    var isbn = Console.ReadLine() ?? string.Empty;
                    Console.Write("Author: ");
                    var author = Console.ReadLine() ?? string.Empty;
                    Console.Write("Publisher: ");
                    var publisher = Console.ReadLine() ?? string.Empty;
                    Console.Write("Year: ");
                    int.TryParse(Console.ReadLine(), out var year);
                    Console.Write("Tags (comma separated): ");
                    var tagsInput = Console.ReadLine() ?? string.Empty;
                    var tags = tagsInput.Split(new[] { ',' }, StringSplitOptions.RemoveEmptyEntries).Select(t => t.Trim()).ToList();
                    Console.Write("How many copies to add?: ");
                    int.TryParse(Console.ReadLine(), out var copiesCount);

                    var newBook = new Book
                    {
                        Title = title,
                        ISBN = isbn,
                        Author = author,
                        Publisher = publisher,
                        year = year,
                        tags = tags,
                        Copies = new List<BookCopy>()
                    };

                    for (int c = 1; c <= Math.Max(0, copiesCount); c++)
                    {
                        var copy = new BookCopy(c, newBook, BookStatus.Available);
                        newBook.AddCopy(copy);
                    }

                    library.Catalog ??= new Catalog();
                    library.Catalog.AddBook(newBook);

                    Console.ForegroundColor = ConsoleColor.Green;
                    Console.WriteLine("Book added. Press any key to continue...");
                    Console.ResetColor();
                    Console.ReadKey(true);
                    break; // refresh list
                }
                else
                {
                    // show details of selected book
                    var b = books[selected - 1];
                    Console.Clear();
                    Title("Book Details");
                    Console.WriteLine();
                    Console.WriteLine($"Title: {b.Title}");
                    Console.WriteLine($"ISBN: {b.ISBN}");
                    Console.WriteLine($"Author: {b.Author}");
                    Console.WriteLine($"Publisher: {b.Publisher} ({b.year})");
                    Console.WriteLine($"Copies: {b.Copies?.Count ?? 0} | Available: {b.GetAvailableCopies().Count}");
                    if (b.tags != null && b.tags.Count > 0) Console.WriteLine($"Tags: {string.Join(", ", b.tags)}");
                    Console.WriteLine();
                    Console.ForegroundColor = ConsoleColor.DarkGray;
                    Console.WriteLine("Press any key to go back to the list...");
                    Console.ResetColor();
                    Console.ReadKey(true);
                    break; // back to refreshed list view
                }
            }
        }
    }
}

void RemoveBookInteractive()
{
    if (library.Catalog?.Books == null || library.Catalog.Books.Count == 0)
    {
        Console.ForegroundColor = ConsoleColor.DarkGray;
        Console.WriteLine("No books available to remove.");
        Console.ResetColor();
        return;
    }

    var books = library.Catalog.Books.Values.ToList();
    int selected = 0;
    Console.CursorVisible = false;

    while (true)
    {
        Console.Clear();
        Title("Remove Book - Select a book");
        Console.WriteLine();

        for (int i = 0; i < books.Count; i++)
        {
            var b = books[i];
            if (i == selected)
            {
                Console.BackgroundColor = ConsoleColor.DarkRed;
                Console.ForegroundColor = ConsoleColor.White;
                Console.WriteLine($"> {b.Title} ({b.ISBN})");
                Console.ResetColor();
            }
            else
            {
                Console.ForegroundColor = ConsoleColor.Cyan;
                Console.WriteLine($"  {b.Title} ({b.ISBN})");
                Console.ResetColor();
            }
        }

        Console.WriteLine();
        Console.ForegroundColor = ConsoleColor.DarkGray;
        Console.WriteLine("Use Up/Down to choose, Enter to remove, Esc to cancel.");
        Console.ResetColor();

        var key = Console.ReadKey(true);
        if (key.Key == ConsoleKey.UpArrow)
            selected = (selected - 1 + books.Count) % books.Count;
        else if (key.Key == ConsoleKey.DownArrow)
            selected = (selected + 1) % books.Count;
        else if (key.Key == ConsoleKey.Escape)
        {
            Console.CursorVisible = true;
            return;
        }
        else if (key.Key == ConsoleKey.Enter)
        {
            var toRemove = books[selected];
            library.Catalog.RemoveBook(toRemove);
            Console.Clear();
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine($"Removed: {toRemove.Title} ({toRemove.ISBN})");
            Console.ResetColor();
            Console.CursorVisible = true;
            return;
        }
    }
}

void RegisterMemberInteractive()
{
    // Show members list with option to add new
    while (true)
    {
        var members = library.Members ?? new List<Member>();
        int selected = 0; // 0 => add new, 1..n => existing members
        Console.CursorVisible = false;

        while (true)
        {
            Console.Clear();
            Title("Members");
            Console.WriteLine();

            // Add new option
            if (selected == 0)
            {
                Console.BackgroundColor = ConsoleColor.DarkGreen;
                Console.ForegroundColor = ConsoleColor.White;
                Console.WriteLine("> Add New Member");
                Console.ResetColor();
            }
            else
            {
                Console.ForegroundColor = ConsoleColor.Cyan;
                Console.WriteLine("  Add New Member");
                Console.ResetColor();
            }

            for (int i = 0; i < members.Count; i++)
            {
                var idx = i + 1;
                var m = members[i];
                if (selected == idx)
                {
                    Console.BackgroundColor = ConsoleColor.DarkYellow;
                    Console.ForegroundColor = ConsoleColor.Black;
                    Console.WriteLine($"> {m.Name} (ID: {m.MemberId})");
                    Console.ResetColor();
                }
                else
                {
                    Console.ForegroundColor = ConsoleColor.Cyan;
                    Console.WriteLine($"  {m.Name} (ID: {m.MemberId})");
                    Console.ResetColor();
                }
            }

            Console.WriteLine();
            Console.ForegroundColor = ConsoleColor.DarkGray;
            Console.WriteLine("Use Up/Down to navigate, Enter to select, Esc to return.");
            Console.ResetColor();

            var key = Console.ReadKey(true);
            if (key.Key == ConsoleKey.UpArrow)
                selected = (selected - 1 + (members.Count + 1)) % (members.Count + 1);
            else if (key.Key == ConsoleKey.DownArrow)
                selected = (selected + 1) % (members.Count + 1);
            else if (key.Key == ConsoleKey.Escape)
            {
                Console.CursorVisible = true;
                return; // back to admin menu
            }
            else if (key.Key == ConsoleKey.Enter)
            {
                if (selected == 0)
                {
                    // Add new member flow
                    Console.Clear();
                    Title("Register New Member");
                    Console.WriteLine();
                    Console.Write("Member Id (number): ");
                    int.TryParse(Console.ReadLine(), out var id);
                    Console.Write("Name: ");
                    var name = Console.ReadLine() ?? string.Empty;
                    Console.Write("Email: ");
                    var email = Console.ReadLine() ?? string.Empty;
                    Console.Write("Phone: ");
                    var phone = Console.ReadLine() ?? string.Empty;
                    Console.Write("Member type (student/teacher): ");
                    var type = (Console.ReadLine() ?? string.Empty).ToLower();

                    Member newMember;
                    if (type == "student")
                    {
                        Console.Write("Max books allowed: ");
                        int.TryParse(Console.ReadLine(), out var max);
                        var sm = new StudentMember(id, name, email, phone, max) { BorrowRecords = new List<BorrowRecord>() };
                        newMember = sm;
                    }
                    else
                    {
                        newMember = new Member { MemberId = id, Name = name, Email = email, PhoneNumber = phone, BorrowRecords = new List<BorrowRecord>() };
                    }

                    library.Members ??= new List<Member>();
                    library.Members.Add(newMember);
                    Console.ForegroundColor = ConsoleColor.Green;
                    Console.WriteLine("Member registered. Press any key to continue...");
                    Console.ResetColor();
                    Console.ReadKey(true);
                    break; // refresh list
                }
                else
                {
                    // show details
                    var m = members[selected - 1];
                    Console.Clear();
                    Title("Member Details");
                    Console.WriteLine();
                    Console.WriteLine($"Name: {m.Name}");
                    Console.WriteLine($"ID: {m.MemberId}");
                    Console.WriteLine($"Email: {m.Email}");
                    Console.WriteLine($"Phone: {m.PhoneNumber}");
                    if (m is StudentMember smem)
                        Console.WriteLine($"Type: Student (MaxBooks: {smem.MaxBooksAllowed})");
                    else
                        Console.WriteLine("Type: Teacher/Other");

                    Console.WriteLine();
                    Console.ForegroundColor = ConsoleColor.DarkGray;
                    Console.WriteLine("Press any key to go back to the list...");
                    Console.ResetColor();
                    Console.ReadKey(true);
                    break; // back to refreshed list
                }
            }
        }
    }
}

void BorrowBookInteractive()
{
    // Select member from list
    var members = library.Members ?? new List<Member>();
    if (members.Count == 0)
    {
        Console.ForegroundColor = ConsoleColor.DarkGray;
        Console.WriteLine("No members registered.");
        Console.ResetColor();
        return;
    }

    int mSelected = 0;
    Console.CursorVisible = false;
    while (true)
    {
        Console.Clear();
        Title("Select Member to Borrow");
        Console.WriteLine();
        for (int i = 0; i < members.Count; i++)
        {
            var m = members[i];
            if (i == mSelected)
            {
                Console.BackgroundColor = ConsoleColor.DarkYellow;
                Console.ForegroundColor = ConsoleColor.Black;
                Console.WriteLine($"> {m.Name} (ID: {m.MemberId})");
                Console.ResetColor();
            }
            else
            {
                Console.ForegroundColor = ConsoleColor.Cyan;
                Console.WriteLine($"  {m.Name} (ID: {m.MemberId})");
                Console.ResetColor();
            }
        }
        Console.WriteLine();
        Console.ForegroundColor = ConsoleColor.DarkGray;
        Console.WriteLine("Use Up/Down to choose, Enter to select member, Esc to cancel.");
        Console.ResetColor();

        var key = Console.ReadKey(true);
        if (key.Key == ConsoleKey.UpArrow) mSelected = (mSelected - 1 + members.Count) % members.Count;
        else if (key.Key == ConsoleKey.DownArrow) mSelected = (mSelected + 1) % members.Count;
        else if (key.Key == ConsoleKey.Escape) { Console.CursorVisible = true; return; }
        else if (key.Key == ConsoleKey.Enter) break;
    }

    var member = members[mSelected];

    // Select available book
    var availableBooks = (library.Catalog?.Books.Values ?? Enumerable.Empty<Book>())
        .Where(b => b.GetAvailableCopies().Any()).ToList();
    if (availableBooks.Count == 0)
    {
        Console.Clear();
        Console.ForegroundColor = ConsoleColor.DarkGray;
        Console.WriteLine("No available books to borrow.");
        Console.ResetColor();
        Console.CursorVisible = true;
        return;
    }

    int bSelected = 0;
    while (true)
    {
        Console.Clear();
        Title("Select Book to Borrow");
        Console.WriteLine();
        for (int i = 0; i < availableBooks.Count; i++)
        {
            var b = availableBooks[i];
            var avail = b.GetAvailableCopies().Count;
            if (i == bSelected)
            {
                Console.BackgroundColor = ConsoleColor.DarkGreen;
                Console.ForegroundColor = ConsoleColor.White;
                Console.WriteLine($"> {b.Title} ({b.ISBN}) - Available: {avail}");
                Console.ResetColor();
            }
            else
            {
                Console.ForegroundColor = ConsoleColor.Cyan;
                Console.WriteLine($"  {b.Title} ({b.ISBN}) - Available: {avail}");
                Console.ResetColor();
            }
        }
        Console.WriteLine();
        Console.ForegroundColor = ConsoleColor.DarkGray;
        Console.WriteLine("Use Up/Down to choose, Enter to borrow, Esc to cancel.");
        Console.ResetColor();

        var key = Console.ReadKey(true);
        if (key.Key == ConsoleKey.UpArrow) bSelected = (bSelected - 1 + availableBooks.Count) % availableBooks.Count;
        else if (key.Key == ConsoleKey.DownArrow) bSelected = (bSelected + 1) % availableBooks.Count;
        else if (key.Key == ConsoleKey.Escape) { Console.CursorVisible = true; return; }
        else if (key.Key == ConsoleKey.Enter)
        {
            var book = availableBooks[bSelected];
            var copy = book.GetAvailableCopies().FirstOrDefault();
            if (copy == null)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("Selected book has no available copies.");
                Console.ResetColor();
                Console.CursorVisible = true;
                return;
            }

            copy.MarkBorrowed();
            library.BorrowRecords ??= new List<BorrowRecord>();
            member.BorrowRecords ??= new List<BorrowRecord>();

            var br = new BorrowRecord
            {
                BorrowRecordId = library.BorrowRecords.Count + 1,
                Member = member,
                BookCopy = copy,
                BorrowDate = DateTime.Now,
                DueDate = DateTime.Now.AddDays(14)
            };

            member.BorrowRecords.Add(br);
            library.BorrowRecords.Add(br);

            Console.Clear();
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine($"{member.Name} borrowed '{book.Title}' (Copy {copy.CopyId}).");
            Console.ResetColor();
            Console.CursorVisible = true;
            return;
        }
    }
}

void ReturnBookInteractive()
{
    // Show all active borrow records and allow admin to select one to mark returned
    var records = library.BorrowRecords?.Where(r => r.ReturnDate == null).ToList() ?? new List<BorrowRecord>();
    if (records.Count == 0)
    {
        Console.ForegroundColor = ConsoleColor.DarkGray;
        Console.WriteLine("No active borrow records to return.");
        Console.ResetColor();
        return;
    }

    int selected = 0;
    Console.CursorVisible = false;

    while (true)
    {
        Console.Clear();
        Title("Return Book - Select record");
        Console.WriteLine();

        for (int i = 0; i < records.Count; i++)
        {
            var r = records[i];
            var bookTitle = r.BookCopy?.Book?.Title ?? "Unknown";
            var isbn = r.BookCopy?.Book?.ISBN ?? "?";
            var copyId = r.BookCopy?.CopyId ?? 0;
            var borrower = r.Member?.Name ?? "Unknown";
            var due = r.DueDate.ToShortDateString();

            string line = $"> {bookTitle} ({isbn}) - Copy {copyId} | Borrower: {borrower} | Due: {due}";

            if (i == selected)
            {
                Console.BackgroundColor = ConsoleColor.DarkYellow;
                Console.ForegroundColor = ConsoleColor.Black;
                Console.WriteLine(line);
                Console.ResetColor();
            }
            else
            {
                Console.ForegroundColor = ConsoleColor.Cyan;
                Console.WriteLine(line);
                Console.ResetColor();
            }
        }

        Console.WriteLine();
        Console.ForegroundColor = ConsoleColor.DarkGray;
        Console.WriteLine("Use Up/Down to choose, Enter to return selected book, Esc to cancel.");
        Console.ResetColor();

        var key = Console.ReadKey(true);
        if (key.Key == ConsoleKey.UpArrow)
            selected = (selected - 1 + records.Count) % records.Count;
        else if (key.Key == ConsoleKey.DownArrow)
            selected = (selected + 1) % records.Count;
        else if (key.Key == ConsoleKey.Escape)
        {
            Console.CursorVisible = true;
            return;
        }
        else if (key.Key == ConsoleKey.Enter)
        {
            var rec = records[selected];
            rec.MarkReturned(DateTime.Now);
            Console.Clear();
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine($"Returned: {rec.BookCopy?.Book?.Title ?? "Unknown"} (Copy {rec.BookCopy?.CopyId}) borrowed by {rec.Member?.Name ?? "Unknown"}.");
            Console.ResetColor();
            Console.WriteLine("Press any key to continue...");
            Console.ReadKey(true);
            Console.CursorVisible = true;
            return;
        }
    }
}

void DrawStudentScreen()
{
    Console.WriteLine();
    Console.ForegroundColor = ConsoleColor.Green;
    Console.WriteLine("=== Student Portal ===");
    Console.ResetColor();

    // Show current student's borrowed books
    Console.ForegroundColor = ConsoleColor.Yellow;
    Console.WriteLine($"Student: {student.Name} (ID: {student.MemberId})");
    Console.ResetColor();

    if (student.BorrowRecords != null && student.BorrowRecords.Count > 0)
    {
        Console.WriteLine("Borrowed books:");
        foreach (var br in student.BorrowRecords)
        {
            var title = br.BookCopy?.Book?.Title ?? "Unknown";
            var due = br.DueDate.ToShortDateString();
            Console.WriteLine($"- {title} | Due: {due}");
        }
    }
    else
    {
        Console.WriteLine("No borrowed books.");
    }

    Console.WriteLine();
    Console.ForegroundColor = ConsoleColor.DarkGray;
    Console.WriteLine("Press any key to exit...");
    Console.ResetColor();
    Console.ReadKey();
}

void ListBooksInteractive()
{
    Console.WriteLine();
    Console.ForegroundColor = ConsoleColor.Yellow;
    Console.WriteLine("Books in Catalog:");
    Console.ResetColor();

    if (library.Catalog?.Books == null || library.Catalog.Books.Count == 0)
    {
        Console.WriteLine("(No books found)");
        return;
    }

    foreach (var kv in library.Catalog.Books)
    {
        var b = kv.Value;
        Console.ForegroundColor = ConsoleColor.Cyan;
        Console.WriteLine($"Title: {b.Title}");
        Console.ResetColor();
        Console.WriteLine($"  ISBN: {b.ISBN}");
        Console.WriteLine($"  Author: {b.Author}");
        Console.WriteLine($"  Publisher: {b.Publisher} ({b.year})");
        Console.WriteLine($"  Copies: {b.Copies?.Count ?? 0} | Available: {b.GetAvailableCopies().Count}");
        if (b.tags != null && b.tags.Count > 0)
            Console.WriteLine($"  Tags: {string.Join(", ", b.tags)}");
        Console.WriteLine();
    }
}

switch (choice)
{
    case "Admin":
        DrawAdminScreen();
        break;
    case "Student":
        DrawStudentScreen();
        break;
    default:
        Console.WriteLine();
        Console.ForegroundColor = ConsoleColor.Red;
        Console.WriteLine("Exiting...");
        Console.ResetColor();
        break;
}
