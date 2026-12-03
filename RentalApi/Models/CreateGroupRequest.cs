using System.ComponentModel.DataAnnotations;

namespace LanguageLearnApi.Models;

/// <summary>
/// Запрос на создание новой учебной группы.
/// </summary>
public class CreateGroupRequest
{
    /// <summary>
    /// Название изучаемого языка или курса (от 2 до 100 символов).
    /// </summary>
    /// <example>Английский язык</example>
    [Required(ErrorMessage = "Укажите название языка")]
    [StringLength(100, MinimumLength = 2, ErrorMessage = "Название языка должно быть от 2 до 100 символов")]
    public string Language { get; set; } = "";

    /// <summary>
    /// ФИО или имя преподавателя, закреплённого за группой.
    /// </summary>
    /// <example>Иванов Иван Иванович</example>
    [Required(ErrorMessage = "Укажите преподавателя")]
    public string Teacher { get; set; } = "";

    /// <summary>
    /// Средний балл или рейтинг группы (от 1.0 до 5.0).
    /// </summary>
    /// <example>4.5</example>
    [Range(1.0, 5.0, ErrorMessage = "Рейтинг должен быть в диапазоне от 1.0 до 5.0")]
    public decimal Rating { get; set; } = 1.0m;

    /// <summary>
    /// Ссылка на чат, расписание или учебные материалы группы.
    /// </summary>
    /// <example>https://t.me/english_group</example>
    public string? Link { get; set; }
}