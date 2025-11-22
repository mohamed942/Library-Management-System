using System;
using System.Collections.Generic;
using System.Text;

namespace Domain;
public class Member
{
    public int MemberId { get; set; }
    public string? Name { get; set; }
    public string? Email { get; set; }
    public string? PhoneNumber { get; set; }
    public List<BorrowRecord>? BorrowRecords { get; set; } = new List<BorrowRecord>();

    public Member() { }

    public Member(int memberId, string name, string email, string phoneNumber)
    {
        MemberId = memberId;
        Name = name;
        Email = email;
        PhoneNumber = phoneNumber;
    }
    public void AddBorrowRecord(BorrowRecord record)
    {
        BorrowRecords?.Add(record);
    }
    public void RemoveBorrowRecord(BorrowRecord record)
    {
        BorrowRecords?.Remove(record);
    }

}

public class BorrowRecord
{
    public int BorrowRecordId { get; set; }
    public Member? Member { get; set; }
    public BookCopy? BookCopy { get; set; }
    public DateTime BorrowDate { get; set; }
    public DateTime DueDate { get; set; }
    public DateTime? ReturnDate { get; set; }
    public static float fineAmount { get; set; }

    public BorrowRecord() { }
    public BorrowRecord(int borrowRecordId, Member member, BookCopy bookCopy, DateTime borrowDate, DateTime dueDate)
     {
          BorrowRecordId = borrowRecordId;
          Member = member;
          BookCopy = bookCopy;
          BorrowDate = borrowDate;
          DueDate = dueDate;
          fineAmount = 5;
    }

    bool IsOverdue() => ReturnDate == null && DateTime.Now > DueDate;
    public float CalculateFine() => IsOverdue() ? fineAmount : 0;

    public void MarkReturned(DateTime returnDate)
    {
        ReturnDate = returnDate;
        BookCopy?.MarkReturned();
    }

}

public class StudentMember : Member
{

    public int MaxBooksAllowed { get; set; } 

    public StudentMember(int memberId, string name, string email, string phoneNumber, int maxBook): base(memberId,name,email,phoneNumber){ 
    MaxBooksAllowed = maxBook;
    }

    public override string ToString()
    {
        var borrowedBooks = BorrowRecords != null ? string.Join(", ", BorrowRecords
            .Select(br => br.BookCopy?.Book?.Title)) : "None";
        var output = "StudentMember: " + Name + ", MaxBooksAllowed: " + MaxBooksAllowed
            + "\n"+$"Borrow Books are: {borrowedBooks}";

        return output ;
    }
}

public class TeacherMember : Member
{
}

