namespace ContractHub.Application.Settings.Dtos;

public class SettingsDto
{
    public string PreferredLanguage { get; set; } = "en";
    public string PreferredTheme { get; set; } = "light";
    public bool NotificationsEnabled { get; set; } = true;
}

