using System.ComponentModel.DataAnnotations;

public static class ValidationMessageProvider
{
    private static readonly Dictionary<string, string> _propertyMessages = new(StringComparer.OrdinalIgnoreCase);
    private static bool _loaded = false;

    public static void LoadValidationMessagesFromModelTypes(params Type[] modelTypes)
    {
        if (_loaded) return;

        foreach (var type in modelTypes)
        {
            foreach (var prop in type.GetProperties())
            {
                var validationAttr = prop
                    .GetCustomAttributes(typeof(ValidationAttribute), true)
                    .Cast<ValidationAttribute>()
                    .FirstOrDefault(attr => !string.IsNullOrWhiteSpace(attr.ErrorMessage));

                if (validationAttr != null)
                {
                    _propertyMessages[prop.Name] = validationAttr.ErrorMessage!;
                }
            }
        }

        _loaded = true;
    }

    public static string GetMessageForProperty(string propertyName)
    {
        return _propertyMessages.TryGetValue(propertyName, out var message)
            ? message
            : $"{propertyName} is invalid or improperly formatted.";
    }
}
