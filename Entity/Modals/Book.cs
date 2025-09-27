using System.ComponentModel.DataAnnotations;

namespace Entity.Modals
{
    public class Book
    {
      
        [Key]
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Isbn { get; set; } = string.Empty;
        public int PublicationYear { get; set; }
        public int Stok { get; set; }
        public int AvabilableStock { get; set; }
        public int AuthorId { get; set; }

        //// Navigation Property
        public Author? Author { get; set; }
        public ICollection<Transaction>? Transactions { get; set; } = [];


    }
}
