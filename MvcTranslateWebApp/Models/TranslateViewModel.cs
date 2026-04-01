using System.ComponentModel.DataAnnotations;

namespace MvcTranslateWebApp.Models
{
    public class TranslateViewModel
    {
        // --- Input ---
        [Required]
        public string SourceLanguageCode { get; set; } = "en";

        public string SourceLanguageName { get; set; } = "English";

        [Required]
        public string TargetLanguageCode { get; set; } = string.Empty;

        public string TargetLanguageName { get; set; } = string.Empty;

        [Required]
        [StringLength(5000, ErrorMessage = "Text must be under 5000 characters.")]
        public string InputText { get; set; } = string.Empty;

        // --- Capability flags (populated from JS selector) ---
        public bool SupportsCloud       { get; set; }
        public bool SupportsContainers  { get; set; }
        public bool SupportsCustom      { get; set; }
        public bool SupportsAutoDetect  { get; set; }
        public bool SupportsDictionary  { get; set; }
        public bool SupportsLlm         { get; set; }
        public bool SupportsAdaptive    { get; set; }

        // --- Output ---
        public string? TranslatedText   { get; set; }
        public string? DetectedLanguage { get; set; }
        public string? ErrorMessage     { get; set; }

        public bool HasResult => TranslatedText != null;
        public bool HasError  => ErrorMessage  != null;

        public int SupportedServiceCount =>
            (SupportsCloud       ? 1 : 0) +
            (SupportsContainers  ? 1 : 0) +
            (SupportsCustom      ? 1 : 0) +
            (SupportsAutoDetect  ? 1 : 0) +
            (SupportsDictionary  ? 1 : 0) +
            (SupportsLlm         ? 1 : 0) +
            (SupportsAdaptive    ? 1 : 0);
    }
}
