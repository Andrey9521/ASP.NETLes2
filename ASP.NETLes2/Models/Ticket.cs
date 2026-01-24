namespace ASP.NETLes2.Models
{
    public record class Ticket(
        int Id,
        string Title,
        string Description,
        decimal Price,
        DateTime IssueDate,
        DateTime? ExpiryDate,
        string OwnerName,
        bool IsActive
    );
}



