using Entity.BaseModal;
using System.ComponentModel.DataAnnotations;

namespace Entity.Modals
{
    public class Author : IBaseEntity
    {
        public Author(string firstName, string lastName, string biography, DateTime birthDate)
        {
            FirstName = firstName;
            LastName = lastName;
            Biography = biography;
            BirthDate = birthDate;

        }

        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string Biography { get; set; }
        public DateTime BirthDate { get; set; }

        // Navigation Property
        public ICollection<Book>? Books { get; set; } 
    }
}
