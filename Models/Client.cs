using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace mock_test2.Models
{
    [Table("Client")]
    public class Client
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }

        [Required]
        [MaxLength(50)]
        [Column("FirstName")]
        public string FirstName { get; set; } = string.Empty;

        [Required]
        [StringLength(100)]
        [Column("LastName")]
        public string LastName { get; set; } = string.Empty;

        public List<Order> Orders { get; set; } = new();

        [NotMapped]
        public string FullName => $"{FirstName} {LastName}";
    }
}
