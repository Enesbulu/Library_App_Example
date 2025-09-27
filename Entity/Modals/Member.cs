using Entity.BaseModal;

namespace Entity.Modals
{
    public class Member : IBaseEntity
    {
        public Member(string firstName, string lastName, string email, string phoneNumber, DateTime membershipDate)
        {
            FirstName = firstName;
            LastName = lastName;
            Email = email;
            PhoneNumber = phoneNumber;
            MembershipDate = membershipDate;
        }

        public string FirstName { get; set; }
        public string LastName { get; set; } 
        public string Email { get; set; }
        public string PhoneNumber { get; set; }
        public DateTime MembershipDate { get; set; }

        // Navigation Property
        public ICollection<Transaction> Transactions { get; set; } = new List<Transaction>();
    }
}
