namespace SecureVault.Models
{
    public class Document
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Content { get; set; } = string.Empty;
        public string Category { get; set; } = string.Empty; // "Public", "Internal", "Confidential"

        // Ye field store karega ke document kisne upload kiya
        public string UploadedByUserId { get; set; } = string.Empty;
        public string UploadedByName { get; set; } = string.Empty;
        public DateTime UploadedAt { get; set; } = DateTime.UtcNow;

        // Manager approve/reject kare ga
        public string Status { get; set; } = "Pending"; // Pending, Approved, Rejected
    }
}