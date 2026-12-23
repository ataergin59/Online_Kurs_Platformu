namespace OnlineKurs.Api.Entities;

/// <summary>Sepetin satın alınmasıyla oluşan sipariş (ödeme demo amaçlıdır, para çekilmez).</summary>
public class Order
{
    public int Id { get; set; }
    public int UserId { get; set; }
    public decimal Total { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public User User { get; set; } = null!;
    public ICollection<OrderItem> Items { get; set; } = new List<OrderItem>();
}

/// <summary>Siparişteki kurs. Başlık ve fiyat satın alma anındaki haliyle saklanır.</summary>
public class OrderItem
{
    public int Id { get; set; }
    public int OrderId { get; set; }
    public int? CourseId { get; set; }
    public string CourseTitle { get; set; } = string.Empty;
    public decimal Price { get; set; }

    public Order Order { get; set; } = null!;
    public Course? Course { get; set; }
}
