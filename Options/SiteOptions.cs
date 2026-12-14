namespace NoteManager.Options
{
    public class SiteOptions
    {
        public string SiteName { get; set; } = "NoteManager";

        public string Version { get; set; } = "1.0.0";

        public bool EnableImageAttachments { get; set; } = true;
    }
}