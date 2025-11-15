// DTOs/BookResponseDto.cs
namespace BookManagementAPI.DTOs
{
    /// <summary>
    /// Data Transfer Object for returning book data to client
    /// Includes all book properties including generated IDs and timestamps
    /// </summary>
    public class BookResponseDto
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Author { get; set; } = string.Empty;
        public string ISBN { get; set; } = string.Empty;
        public DateTime PublishedDate { get; set; }
        public string? Description { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }
    }
}