namespace TodoApiPg.Models
{
    public class TodoItem
    {
        public int Id { get; set; }          // Primary key

        public string Title { get; set; } = string.Empty;   // Task title

        public string? Description { get; set; }            // Optional description

        public bool IsCompleted { get; set; }               // Status flag

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow; // Created timestamp
    }
}