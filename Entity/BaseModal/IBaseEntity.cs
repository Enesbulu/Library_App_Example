using System.ComponentModel.DataAnnotations;

namespace Entity.BaseModal
{
    public abstract class IBaseEntity
    {
        [Key]
        public int Id { get; set; } 
    }
}
