namespace Mentor.Models
{
    public class PricePlan
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public decimal Price { get; set; }
        public bool IsActive { get; set; }
        public bool IsAdvanced { get; set; }
    }
}
