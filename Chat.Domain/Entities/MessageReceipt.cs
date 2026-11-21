namespace Chat.Domain.Entities;

public class MessageReceipt
{
    public Guid Id { get; set; }

    public Guid MessageId { get; set; }
    public Message Message { get; set; } = null!;

    public Guid UserId { get; set; }
    public User User { get; set; } = null!;

    public DateTime? DeliveredAt { get; set; }
    public DateTime? ReadAt { get; set; }
}