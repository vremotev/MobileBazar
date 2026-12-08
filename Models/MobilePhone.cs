namespace MobileBazar.Models;

public class MobilePhone
{
    public int MobileId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Brand { get; set; } = string.Empty;
    public decimal Price { get; set; }
    public decimal OriginalPrice { get; set; }
    public int DiscountPercent { get; set; }
    public string Ram { get; set; } = string.Empty;
    public string Storage { get; set; } = string.Empty;
    public double Rating { get; set; }
    public int ReviewCount { get; set; }
    public string ImageUrl { get; set; } = string.Empty;
    public List<string> GalleryImages { get; set; } = new();
    public string DisplaySize { get; set; } = string.Empty;
    public string DisplayResolution { get; set; } = string.Empty;
    public string Processor { get; set; } = string.Empty;
    public string BatteryCapacity { get; set; } = string.Empty;
    public string RearCamera { get; set; } = string.Empty;
    public string FrontCamera { get; set; } = string.Empty;
    public string OperatingSystem { get; set; } = string.Empty;
    public bool Supports5G { get; set; }
    public List<string> AvailableColors { get; set; } = new();
    public bool IsTrending { get; set; }
    public bool IsLatest { get; set; }
    public string Description { get; set; } = string.Empty;

    public bool HasDiscount => DiscountPercent > 0;
    public string FormattedPrice => $"${Price:N0}";
    public string FormattedOriginalPrice => $"${OriginalPrice:N0}";
    public string DiscountBadge => $"{DiscountPercent}% OFF";
    public string NetworkSupport => Supports5G ? "5G Supported" : "4G LTE";
    public string SpecsSummary => $"{Ram} • {Storage}";
    public string ColorsSummary => string.Join(", ", AvailableColors);
}
