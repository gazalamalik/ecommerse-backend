namespace GlamoraAPI.Models
{
    public class Banner
    {
        public int Id { get; set; }
        public string ImageUrl { get; set; }
        public string AltText { get; set; }
        public bool IsActive { get; set; }
        public int SortOrder { get; set; }

    }
}
