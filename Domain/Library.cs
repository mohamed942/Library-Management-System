using System;
using System.Collections.Generic;
using System.Text;

namespace Domain
{
    public class Library
    {
        public Catalog Catalog { get; set; }
        public List<Member> Members { get; set; }
        public List<Book> BorrowRecords { get; set; }

        public void RegisterMember(Member member)
        {
            Members.Add(member);
        }
        public void BorrowBook(int memberId, string isbn)
        {
            Member member = Members.FirstOrDefault(m => m.MemberId == memberId);
            Book book = Catalog.SearchByISBN(isbn);
            
            if(book != null && member != null)
            {
                BorrowRecords.Add(book);
                
            }

        }
        public void ReturnBook(int memberId, string isbn)
        {

        }
        public void OverdueReport()
        {

        }
    }
}
