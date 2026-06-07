using System.ComponentModel.DataAnnotations;

namespace mock_test2.DTOs
{
    public class PutStatusDTO
    {
        [Required]
        public string StatusName { get; set; }

    }
}
