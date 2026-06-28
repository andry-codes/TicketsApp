namespace ReactWithASP.Server.Server
{
    public class Ticket
    {
        public int Id { get; set; }

        public string Title { get; set; } = string.Empty;

        public string Description { get; set; } = string.Empty;

        public string Status { get; set; } = "Open";

        public string Priority { get; set; } = "Medium";

        public DateTime CreatedDate { get; set; }

        public string CreatedBy { get; set; } = string.Empty;
    }
}
