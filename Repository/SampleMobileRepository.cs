using MobileBazar.Models;

namespace MobileBazar.Repository;

public class SampleMobileRepository : IMobileRepository
{
    private readonly List<MobilePhone> _mobiles;
    private readonly List<BrandItem> _brands;
    private readonly List<BannerItem> _banners;

    public SampleMobileRepository()
    {
        _brands = new List<BrandItem>
        {
            new() { Name = "Apple", Tagline = "iPhone Series", BadgeColor = "#0A192F", Initials = "AP" },
            new() { Name = "Samsung", Tagline = "Galaxy S & Z", BadgeColor = "#1428A0", Initials = "SM" },
            new() { Name = "OnePlus", Tagline = "Flagship Killer", BadgeColor = "#EB0028", Initials = "1+" },
            new() { Name = "Xiaomi", Tagline = "HyperOS Power", BadgeColor = "#FF6900", Initials = "MI" },
            new() { Name = "Vivo", Tagline = "ZEISS Imaging", BadgeColor = "#415FFF", Initials = "VV" },
            new() { Name = "Oppo", Tagline = "Find & Reno", BadgeColor = "#1D8348", Initials = "OP" },
            new() { Name = "Realme", Tagline = "Dare to Leap", BadgeColor = "#D4AC0D", Initials = "RM" },
            new() { Name = "Google Pixel", Tagline = "Pure AI Camera", BadgeColor = "#1A73E8", Initials = "PX" }
        };

        _banners = new List<BannerItem>
        {
            new()
            {
                Title = "iPhone 16 Pro Max",
                Subtitle = "Titanium design. A18 Pro chip. Up to 10% off.",
                BadgeText = "HOT DEAL",
                BackgroundColor = "#0A192F",
                TargetBrand = "Apple"
            },
            new()
            {
                Title = "Galaxy S24 Ultra",
                Subtitle = "Galaxy AI is here. 200MP ProVisual Engine.",
                BadgeText = "FLAGSHIP",
                BackgroundColor = "#172A45",
                TargetBrand = "Samsung"
            },
            new()
            {
                Title = "OnePlus 13 5G",
                Subtitle = "Snapdragon 8 Elite & 6000mAh Silicon Battery.",
                BadgeText = "NEW ARRIVAL",
                BackgroundColor = "#7C2D12",
                TargetBrand = "OnePlus"
            }
        };

        _mobiles = new List<MobilePhone>
        {
            new()
            {
                MobileId = 1,
                Name = "iPhone 16 Pro Max",
                Brand = "Apple",
                Price = 1199,
                OriginalPrice = 1299,
                DiscountPercent = 8,
                Ram = "8 GB",
                Storage = "256 GB",
                Rating = 4.9,
                ReviewCount = 1420,
                ImageUrl = "https://fdn2.gsmarena.com/vv/bigpic/apple-iphone-16-pro-max.jpg",
                GalleryImages = new()
                {
                    "https://fdn2.gsmarena.com/vv/bigpic/apple-iphone-16-pro-max.jpg",
                    "https://fdn2.gsmarena.com/vv/bigpic/apple-iphone-16-pro.jpg"
                },
                DisplaySize = "6.9-inch",
                DisplayResolution = "1320 x 2868 px, LTPO Super Retina XDR OLED, 120Hz",
                Processor = "Apple A18 Pro (3 nm)",
                BatteryCapacity = "4685 mAh, 25W MagSafe",
                RearCamera = "48 MP (wide) + 12 MP (5x telephoto) + 48 MP (ultrawide)",
                FrontCamera = "12 MP TrueDepth, 4K Dolby Vision",
                OperatingSystem = "iOS 18",
                Supports5G = true,
                AvailableColors = new() { "Desert Titanium", "Natural Titanium", "White Titanium", "Black Titanium" },
                IsTrending = true,
                IsLatest = true,
                Description = "Forged in titanium with a larger 6.9-inch Super Retina XDR display, Camera Control, and A18 Pro chip."
            },
            new()
            {
                MobileId = 2,
                Name = "iPhone 16",
                Brand = "Apple",
                Price = 799,
                OriginalPrice = 849,
                DiscountPercent = 6,
                Ram = "8 GB",
                Storage = "128 GB",
                Rating = 4.7,
                ReviewCount = 980,
                ImageUrl = "https://fdn2.gsmarena.com/vv/bigpic/apple-iphone-16.jpg",
                GalleryImages = new()
                {
                    "https://fdn2.gsmarena.com/vv/bigpic/apple-iphone-16.jpg",
                    "https://fdn2.gsmarena.com/vv/bigpic/apple-iphone-16-plus.jpg"
                },
                DisplaySize = "6.1-inch",
                DisplayResolution = "1179 x 2556 px, Super Retina XDR OLED, 60Hz",
                Processor = "Apple A18 (3 nm)",
                BatteryCapacity = "3561 mAh, 25W MagSafe",
                RearCamera = "48 MP (wide) + 12 MP (ultrawide)",
                FrontCamera = "12 MP TrueDepth",
                OperatingSystem = "iOS 18",
                Supports5G = true,
                AvailableColors = new() { "Ultramarine", "Teal", "Pink", "White", "Black" },
                IsTrending = false,
                IsLatest = true,
                Description = "Built for Apple Intelligence with the A18 chip, Action button, and 48MP Fusion camera."
            },
            new()
            {
                MobileId = 3,
                Name = "Galaxy S24 Ultra",
                Brand = "Samsung",
                Price = 1149,
                OriginalPrice = 1299,
                DiscountPercent = 12,
                Ram = "12 GB",
                Storage = "256 GB",
                Rating = 4.8,
                ReviewCount = 2150,
                ImageUrl = "https://fdn2.gsmarena.com/vv/bigpic/samsung-galaxy-s24-ultra-5g-sm-s928-stylus.jpg",
                GalleryImages = new()
                {
                    "https://fdn2.gsmarena.com/vv/bigpic/samsung-galaxy-s24-ultra-5g-sm-s928-stylus.jpg",
                    "https://fdn2.gsmarena.com/vv/bigpic/samsung-galaxy-s24-5g-sm-s921.jpg"
                },
                DisplaySize = "6.8-inch",
                DisplayResolution = "1440 x 3120 px, Dynamic LTPO AMOLED 2X, 120Hz",
                Processor = "Snapdragon 8 Gen 3 (4 nm)",
                BatteryCapacity = "5000 mAh, 45W Fast Charging",
                RearCamera = "200 MP + 50 MP (5x periscope) + 10 MP (3x) + 12 MP",
                FrontCamera = "12 MP Dual Pixel",
                OperatingSystem = "Android 14, One UI 6.1.1",
                Supports5G = true,
                AvailableColors = new() { "Titanium Gray", "Titanium Black", "Titanium Violet", "Titanium Yellow" },
                IsTrending = true,
                IsLatest = false,
                Description = "The ultimate Galaxy Ultra with built-in S Pen, titanium frame, Gorilla Armor, and Galaxy AI."
            },
            new()
            {
                MobileId = 4,
                Name = "Galaxy Z Fold 6",
                Brand = "Samsung",
                Price = 1699,
                OriginalPrice = 1899,
                DiscountPercent = 11,
                Ram = "12 GB",
                Storage = "512 GB",
                Rating = 4.6,
                ReviewCount = 540,
                ImageUrl = "https://fdn2.gsmarena.com/vv/bigpic/samsung-galaxy-z-fold6.jpg",
                GalleryImages = new()
                {
                    "https://fdn2.gsmarena.com/vv/bigpic/samsung-galaxy-z-fold6.jpg"
                },
                DisplaySize = "7.6-inch",
                DisplayResolution = "1856 x 2160 px, Foldable Dynamic LTPO AMOLED 2X, 120Hz",
                Processor = "Snapdragon 8 Gen 3 (4 nm)",
                BatteryCapacity = "4400 mAh, 25W Wired",
                RearCamera = "50 MP + 10 MP (3x telephoto) + 12 MP (ultrawide)",
                FrontCamera = "10 MP Cover + 4 MP Under-display",
                OperatingSystem = "Android 14, One UI 6.1.1",
                Supports5G = true,
                AvailableColors = new() { "Silver Shadow", "Pink", "Navy" },
                IsTrending = false,
                IsLatest = true,
                Description = "Thinner, lighter foldable powerhouse with PC-like multitasking and Galaxy AI."
            },
            new()
            {
                MobileId = 5,
                Name = "OnePlus 13",
                Brand = "OnePlus",
                Price = 899,
                OriginalPrice = 949,
                DiscountPercent = 5,
                Ram = "16 GB",
                Storage = "512 GB",
                Rating = 4.8,
                ReviewCount = 870,
                ImageUrl = "https://fdn2.gsmarena.com/vv/bigpic/oneplus-13.jpg",
                GalleryImages = new()
                {
                    "https://fdn2.gsmarena.com/vv/bigpic/oneplus-13.jpg",
                    "https://fdn2.gsmarena.com/vv/bigpic/oneplus-12.jpg"
                },
                DisplaySize = "6.82-inch",
                DisplayResolution = "1440 x 3168 px, LTPO AMOLED, 120Hz",
                Processor = "Snapdragon 8 Elite (3 nm)",
                BatteryCapacity = "6000 mAh, 100W SuperVOOC",
                RearCamera = "50 MP + 50 MP (3x periscope) + 50 MP (ultrawide), Hasselblad",
                FrontCamera = "32 MP",
                OperatingSystem = "Android 15, OxygenOS 15",
                Supports5G = true,
                AvailableColors = new() { "Midnight Ocean", "Black Eclipse", "Arctic Dawn" },
                IsTrending = true,
                IsLatest = true,
                Description = "Flagship speed with Snapdragon 8 Elite, 6000mAh silicon-carbon battery, and Hasselblad cameras."
            },
            new()
            {
                MobileId = 6,
                Name = "OnePlus 12R",
                Brand = "OnePlus",
                Price = 499,
                OriginalPrice = 549,
                DiscountPercent = 9,
                Ram = "8 GB",
                Storage = "128 GB",
                Rating = 4.6,
                ReviewCount = 630,
                ImageUrl = "https://fdn2.gsmarena.com/vv/bigpic/oneplus-12r-new.jpg",
                GalleryImages = new()
                {
                    "https://fdn2.gsmarena.com/vv/bigpic/oneplus-12r-new.jpg"
                },
                DisplaySize = "6.78-inch",
                DisplayResolution = "1264 x 2780 px, LTPO4 AMOLED, 120Hz",
                Processor = "Snapdragon 8 Gen 2 (4 nm)",
                BatteryCapacity = "5500 mAh, 100W SuperVOOC",
                RearCamera = "50 MP + 8 MP + 2 MP",
                FrontCamera = "16 MP",
                OperatingSystem = "Android 14, OxygenOS 14",
                Supports5G = true,
                AvailableColors = new() { "Cool Blue", "Iron Gray" },
                IsTrending = false,
                IsLatest = false,
                Description = "Smooth 120Hz ProXDR display with massive 5500mAh battery and 100W fast charging."
            },
            new()
            {
                MobileId = 7,
                Name = "Xiaomi 14 Ultra",
                Brand = "Xiaomi",
                Price = 1099,
                OriginalPrice = 1249,
                DiscountPercent = 12,
                Ram = "16 GB",
                Storage = "512 GB",
                Rating = 4.8,
                ReviewCount = 710,
                ImageUrl = "https://fdn2.gsmarena.com/vv/bigpic/xiaomi-14-ultra-new.jpg",
                GalleryImages = new()
                {
                    "https://fdn2.gsmarena.com/vv/bigpic/xiaomi-14-ultra-new.jpg"
                },
                DisplaySize = "6.73-inch",
                DisplayResolution = "1440 x 3200 px, LTPO AMOLED, 120Hz",
                Processor = "Snapdragon 8 Gen 3 (4 nm)",
                BatteryCapacity = "5000 mAh, 90W HyperCharge",
                RearCamera = "50 MP (1-inch Leica) + 50 MP (3.2x) + 50 MP (5x) + 50 MP",
                FrontCamera = "32 MP",
                OperatingSystem = "Android 14, HyperOS",
                Supports5G = true,
                AvailableColors = new() { "Black", "White" },
                IsTrending = true,
                IsLatest = false,
                Description = "Leica Summilux optical lens system with variable aperture and pro-grade photography kit support."
            },
            new()
            {
                MobileId = 8,
                Name = "Redmi Note 13 Pro+",
                Brand = "Xiaomi",
                Price = 379,
                OriginalPrice = 429,
                DiscountPercent = 12,
                Ram = "12 GB",
                Storage = "256 GB",
                Rating = 4.5,
                ReviewCount = 1340,
                ImageUrl = "https://fdn2.gsmarena.com/vv/bigpic/xiaomi-redmi-note-13-pro-plus-int.jpg",
                GalleryImages = new()
                {
                    "https://fdn2.gsmarena.com/vv/bigpic/xiaomi-redmi-note-13-pro-plus-int.jpg"
                },
                DisplaySize = "6.67-inch",
                DisplayResolution = "1220 x 2712 px, Curved AMOLED, 120Hz",
                Processor = "MediaTek Dimensity 7200 Ultra",
                BatteryCapacity = "5000 mAh, 120W HyperCharge",
                RearCamera = "200 MP OIS + 8 MP + 2 MP",
                FrontCamera = "16 MP",
                OperatingSystem = "Android 14, HyperOS",
                Supports5G = true,
                AvailableColors = new() { "Midnight Black", "Moonlight White", "Aurora Purple" },
                IsTrending = false,
                IsLatest = false,
                Description = "200MP OIS camera, IP68 water resistance, and 120W HyperCharge at mid-range value."
            },
            new()
            {
                MobileId = 9,
                Name = "Vivo X200 Pro",
                Brand = "Vivo",
                Price = 999,
                OriginalPrice = 1099,
                DiscountPercent = 9,
                Ram = "16 GB",
                Storage = "512 GB",
                Rating = 4.8,
                ReviewCount = 460,
                ImageUrl = "https://fdn2.gsmarena.com/vv/bigpic/vivo-x200-pro.jpg",
                GalleryImages = new()
                {
                    "https://fdn2.gsmarena.com/vv/bigpic/vivo-x200-pro.jpg"
                },
                DisplaySize = "6.78-inch",
                DisplayResolution = "1260 x 2800 px, LTPO AMOLED, 120Hz",
                Processor = "MediaTek Dimensity 9400 (3 nm)",
                BatteryCapacity = "6000 mAh, 90W FlashCharge",
                RearCamera = "50 MP + 200 MP ZEISS APO Telephoto + 50 MP",
                FrontCamera = "32 MP",
                OperatingSystem = "Android 15, Funtouch OS 15",
                Supports5G = true,
                AvailableColors = new() { "Titanium Gray", "Cosmos Black", "Sapphire Blue" },
                IsTrending = true,
                IsLatest = true,
                Description = "200MP ZEISS APO telephoto camera with Dimensity 9400 flagship performance."
            },
            new()
            {
                MobileId = 10,
                Name = "Oppo Find X8 Pro",
                Brand = "Oppo",
                Price = 949,
                OriginalPrice = 1049,
                DiscountPercent = 10,
                Ram = "16 GB",
                Storage = "512 GB",
                Rating = 4.7,
                ReviewCount = 390,
                ImageUrl = "https://fdn2.gsmarena.com/vv/bigpic/oppo-find-x8-pro.jpg",
                GalleryImages = new()
                {
                    "https://fdn2.gsmarena.com/vv/bigpic/oppo-find-x8-pro.jpg"
                },
                DisplaySize = "6.78-inch",
                DisplayResolution = "1264 x 2780 px, LTPO AMOLED, 120Hz",
                Processor = "MediaTek Dimensity 9400 (3 nm)",
                BatteryCapacity = "5910 mAh, 80W SuperVOOC",
                RearCamera = "50 MP Quad Camera with Dual Periscope, Hasselblad",
                FrontCamera = "32 MP",
                OperatingSystem = "Android 15, ColorOS 15",
                Supports5G = true,
                AvailableColors = new() { "Space Black", "Pearl White" },
                IsTrending = false,
                IsLatest = true,
                Description = "Dual periscope telephoto cameras, dedicated Quick Button, and sleek quad-curved display."
            },
            new()
            {
                MobileId = 11,
                Name = "Realme GT 7 Pro",
                Brand = "Realme",
                Price = 699,
                OriginalPrice = 779,
                DiscountPercent = 10,
                Ram = "12 GB",
                Storage = "256 GB",
                Rating = 4.7,
                ReviewCount = 520,
                ImageUrl = "https://fdn2.gsmarena.com/vv/bigpic/realme-gt7-pro.jpg",
                GalleryImages = new()
                {
                    "https://fdn2.gsmarena.com/vv/bigpic/realme-gt7-pro.jpg"
                },
                DisplaySize = "6.78-inch",
                DisplayResolution = "1264 x 2780 px, Eco2 OLED Plus, 120Hz",
                Processor = "Snapdragon 8 Elite (3 nm)",
                BatteryCapacity = "6500 mAh, 120W Ultra Charge",
                RearCamera = "50 MP + 50 MP (3x periscope) + 8 MP",
                FrontCamera = "16 MP",
                OperatingSystem = "Android 15, Realme UI 6.0",
                Supports5G = true,
                AvailableColors = new() { "Mars Orange", "Galaxy Grey" },
                IsTrending = true,
                IsLatest = true,
                Description = "Snapdragon 8 Elite flagship with massive 6500mAh Titan battery and underwater photography mode."
            },
            new()
            {
                MobileId = 12,
                Name = "Google Pixel 9 Pro XL",
                Brand = "Google Pixel",
                Price = 1099,
                OriginalPrice = 1199,
                DiscountPercent = 8,
                Ram = "16 GB",
                Storage = "256 GB",
                Rating = 4.8,
                ReviewCount = 1120,
                ImageUrl = "https://fdn2.gsmarena.com/vv/bigpic/google-pixel-9-pro-xl.jpg",
                GalleryImages = new()
                {
                    "https://fdn2.gsmarena.com/vv/bigpic/google-pixel-9-pro-xl.jpg",
                    "https://fdn2.gsmarena.com/vv/bigpic/google-pixel-9-pro.jpg"
                },
                DisplaySize = "6.8-inch",
                DisplayResolution = "1344 x 2992 px, Super Actua LTPO OLED, 120Hz",
                Processor = "Google Tensor G4 (4 nm)",
                BatteryCapacity = "5060 mAh, 37W Fast Charging",
                RearCamera = "50 MP + 48 MP (5x telephoto) + 48 MP (ultrawide)",
                FrontCamera = "42 MP Dual PD",
                OperatingSystem = "Android 15 (7 years OS updates)",
                Supports5G = true,
                AvailableColors = new() { "Obsidian", "Porcelain", "Hazel", "Rose Quartz" },
                IsTrending = true,
                IsLatest = true,
                Description = "Pure Google AI with Gemini Live, Super Actua display, and pro-level triple rear camera."
            }
        };
    }

    public Task<List<MobilePhone>> GetAllMobilesAsync()
        => Task.FromResult(_mobiles.ToList());

    public Task<MobilePhone?> GetMobileByIdAsync(int mobileId)
        => Task.FromResult(_mobiles.FirstOrDefault(m => m.MobileId == mobileId));

    public Task<List<MobilePhone>> GetMobilesByBrandAsync(string brand)
        => Task.FromResult(_mobiles
            .Where(m => m.Brand.Equals(brand, StringComparison.OrdinalIgnoreCase))
            .ToList());

    public Task<List<MobilePhone>> GetTrendingMobilesAsync()
        => Task.FromResult(_mobiles.Where(m => m.IsTrending).ToList());

    public Task<List<MobilePhone>> GetLatestMobilesAsync()
        => Task.FromResult(_mobiles.Where(m => m.IsLatest).ToList());

    public Task<List<BrandItem>> GetPopularBrandsAsync()
        => Task.FromResult(_brands.ToList());

    public Task<List<BannerItem>> GetPromotionalBannersAsync()
        => Task.FromResult(_banners.ToList());

    public Task AddMobileAsync(MobilePhone mobile)
    {
        mobile.MobileId = _mobiles.Count > 0 ? _mobiles.Max(m => m.MobileId) + 1 : 1;
        _mobiles.Insert(0, mobile);
        return Task.CompletedTask;
    }

    public Task DeleteMobileAsync(int mobileId)
    {
        var item = _mobiles.FirstOrDefault(m => m.MobileId == mobileId);
        if (item is not null)
            _mobiles.Remove(item);
        return Task.CompletedTask;
    }
}
