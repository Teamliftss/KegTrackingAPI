


namespace KegTrackingAPI.DTOs
{
    public class FiilingDto
    {
        public string BatchNo { get; set; }
        public decimal KegTypeId { get; set; }

        public int Quantity { get; set; }

        public string Product { get; set; }

        public int FillLevelPct { get; set; }

        public int FilledBy { get; set; }
    }
}