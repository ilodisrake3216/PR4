using System.ComponentModel.DataAnnotations;

namespace LanguageLearnApi.Models;

/// <summary>
/// Запрос на добавление слушателя в учебную группу.
/// </summary>
public class AddParticipantRequest
{
    /// <summary>
    /// Идентификатор слушателя (целое число больше 0).
    /// </summary>
    /// <example>101</example>
    [Required(ErrorMessage = "Укажите идентификатор слушателя")]
    [Range(1, int.MaxValue, ErrorMessage = "Идентификатор должен быть больше 0")]
    public int ParticipantId { get; set; }
}