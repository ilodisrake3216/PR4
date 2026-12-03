using System.ComponentModel.DataAnnotations;

namespace LanguageLearnApi.Models;

/// <summary>
/// Запрос на отправку оповещения или проверку связи по группе.
/// </summary>
public class PingGroupRequest
{
    /// <summary>
    /// Текст оповещения (от 1 до 500 символов).
    /// </summary>
    /// <example>Напоминание: занятие начнётся в 18:00</example>
    [Required(ErrorMessage = "Текст оповещения обязателен для заполнения")]
    [StringLength(500, MinimumLength = 1, ErrorMessage = "Сообщение не должно превышать 500 символов")]
    public string Message { get; set; } = "";
}