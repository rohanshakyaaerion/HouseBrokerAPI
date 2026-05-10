namespace HouseBrokerApplication.Domain.Entities
{
    public class PropertyImage
    {
        public Guid Id { get; set; }

        public string ImageUrl { get; set; }

        public Guid PropertyListingId { get; set; }
    }
}
