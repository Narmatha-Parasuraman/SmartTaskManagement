namespace SmartTaskManagement.Models
{
    public class TaskItem
    {
        public string id { get; set; } = Guid.NewGuid().ToString();

        public string userId { get; set; } = string.Empty;

        public string title { get; set; } = string.Empty;

        public string description { get; set; } = string.Empty;

        public string priority { get; set; } = "Medium";

        public string status { get; set; } = "New";

        public DateTime dueDate { get; set; }

        public DateTime createdDate { get; set; } = DateTime.UtcNow;

        public string? attachmentUrl { get; set; }

        public string? AttachmentSasUrl { get; set; }

        public bool isDeleted { get; set; } = false;
    }
}
