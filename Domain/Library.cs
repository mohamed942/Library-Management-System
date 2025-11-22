using System;
using System.Collections.Generic;
using System.Text;

namespace Domain
{
    public class Library
    {
        public Catalog? Catalog { get; set; }
        public List<Member> Members { get; set; } = new List<Member>(); 
        public List<BorrowRecord> BorrowRecords { get; set; } = new List<BorrowRecord>();

        public void RegisterMember(Member member)
        {
            Members.Add(member);
        }
        public void BorrowBook(int memberId, string isbn)
        {
            Member? member = Members?.FirstOrDefault(m => m.MemberId == memberId);
            Book? book = Catalog?.SearchByISBN(isbn);
            
            if(book != null && member != null)
            {
                //BorrowRecords.Add(book);
                member?.BorrowRecords?.Add(new BorrowRecord
                {
                    BorrowRecordId = BorrowRecords.Count + 1,
                    Member = member,
                    BookCopy = book.Copies.FirstOrDefault(),
                    BorrowDate = DateTime.Now,
                    DueDate = DateTime.Now.AddDays(14) // Assuming a 2-week borrowing period
                }); 
            }

        }
        public void ReturnBook(int memberId, string isbn)
        {
            Member? member = Members?.FirstOrDefault(m => m.MemberId == memberId);
            Book? book = Catalog?.SearchByISBN(isbn);
            BorrowRecord? borrowRecord = member?.BorrowRecords?.FirstOrDefault(br => br.BookCopy?.Book?.ISBN == isbn 
            && br.Member == member );
            if (borrowRecord != null )
            {

                BorrowRecords.Remove(borrowRecord);
            }
        }
        public void OverdueReport()
        {

        }
    }
}
