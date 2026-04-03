namespace BookStore.Api.Models.Configuration
{
    public class XmlStorageOptions
    {
        public const string SectionName = "XmlStorage";

        public string FilePath { get; set; } = string.Empty;
    }
}
