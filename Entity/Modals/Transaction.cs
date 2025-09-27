using Entity.BaseModal;
using System.ComponentModel.DataAnnotations.Schema;

namespace Entity.Modals
{
    public class Transaction : IBaseEntity
    {
        //[ForeignKey("Member")]
        public int MemberId { get; set; }
        //[ForeignKey("Book")]
        public int BookId { get; set; }
        public DateTime BorrowDate { get; set; }
        public DateTime ReturnDate { get; set; }
        public DateTime? ActualReturnDate { get; set; }
        public bool IsReturned { get; set; }

        // Navigation Property
        public Member Member { get; set; }
        public Book Book { get; set; } 
    }
}
