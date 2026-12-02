namespace Komfort.App.Data
{
    public class LookupItem
    {
        public int Id { get; set; }
        public string Name { get; set; }
    }

    public class ProductListItem
    {
        public int ProductId { get; set; }
        public long Article { get; set; }
        public string Name { get; set; }
        public string ProductTypeName { get; set; }
        public string MaterialTypeName { get; set; }
        public decimal MinPartnerPrice { get; set; }
        public int ManufacturingTime { get; set; }

        public string TitleText => $"{ProductTypeName} | {Name}";
        public string ArticleText => $"Артикул: {Article}";
        public string PriceText => $"Минимальная стоимость для партнера: {MinPartnerPrice:N2}";
        public string MaterialText => $"Основной материал: {MaterialTypeName}";
        public string TimeText => $"Время изготовления: {ManufacturingTime} ч";
    }

    public class ProductRecord
    {
        public int ProductId { get; set; }
        public long Article { get; set; }
        public string Name { get; set; }
        public int ProductTypeId { get; set; }
        public int MaterialTypeId { get; set; }
        public decimal MinPartnerPrice { get; set; }
    }

    public class WorkshopRow
    {
        public string WorkshopName { get; set; }
        public int StaffCount { get; set; }
        public double Hours { get; set; }

        public string HoursText => Hours.ToString("0.##");
    }
}
