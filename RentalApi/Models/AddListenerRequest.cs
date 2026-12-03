namespace LanguageLearnApi.Models;

/// <summary>
/// Запрос на регистрацию слушателя.
/// </summary>
public sealed class AddListenerRequest
{
    /// <summary>
    /// Идентификатор слушателя.
    /// </summary>
    /// <example>1</example>
    public int Listener { get; set; } = 0;
}