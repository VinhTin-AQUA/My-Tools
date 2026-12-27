namespace QuickTools.Core.DTOs.GoogleSheetPasswordManagerDTOs
{
    public class DeleteGoogleSheetPasswordManagerRequest
    {
        public int Id { get; set; }
    }

    #region config

    public class SetConfigGoogleSheetPasswordManagerRequest
    {
        public string? Key { get; set; }
        public string? Url { get; set; }
        public string? ApiKey { get; set; }
    }

    public class SetConfigGoogleSheetPasswordManagerResponse
    {
        public string Key { get; set; } = string.Empty;
        public string Url { get; set; } = string.Empty;
        public string ApiKey { get; set; } = string.Empty;
    }

    public class VerifyKeyGoogleSheetPasswordManagerRequest
    {
        public string Key { get; set; } = string.Empty;
    }

    public class VerifyKeyGoogleSheetPasswordManagerResponse
    {
        public bool IsValid { get; set; }
    }

    #endregion
}
