namespace Application.Features.SmartphoneFeature.Dtos
{
    public class SmartphoneDTO
    {
        public Guid Id { get; set; }
        public string Brand { get; set; }
        public string Model { get; set; }
        public int Price { get; set; }
        public string StorageGb { get; set; }
        public string OperatingSystem { get; set; }
        public string Ram { get; set; }
        public string Battery { get; set; }
        public string Connectivity { get; set; }
        public string imageUrl { get; set; }
    }
}
