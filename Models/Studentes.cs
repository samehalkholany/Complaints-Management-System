using System.ComponentModel.DataAnnotations;

namespace Bookstore.Models
{
    public class Studentes
    {
        public int Id { get; set; }
        [Required]
        [MaxLength(20)]
        [MinLength(5)]
        public string Name { get; set; }
        [Required]

        public string Adrress { get; set; }

        public string Tagder { get; set; }

       // public Author Authoes { get; set; }    
    }
}
