using System.ComponentModel.DataAnnotations;

namespace BookManagementAPI.Models
{
    /// <summary>
    /// Book model representing the book entity in the database
    /// </summary>
    public class Book
    {
        public int Id { get; set; }
        
        [Required]
        [StringLength(100)]
        public string Title { get; set; } = string.Empty;
        
        [Required]
        [StringLength(100)]
        public string Author { get; set; } = string.Empty;
        
        [Required]
        [StringLength(20)]
        public string ISBN { get; set; } = string.Empty;
        
        [Required]
        public DateTime PublishedDate { get; set; }
        
        [StringLength(500)]
        public string? Description { get; set; }
        
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
    }
}