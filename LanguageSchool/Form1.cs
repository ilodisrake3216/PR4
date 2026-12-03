using System.Diagnostics;
using System.Net;
using System.Net.Http.Json;

namespace LanguageSchool;

public partial class Form1 : Form
{
    private static readonly HttpClient client = new() { BaseAddress = new Uri("http://localhost:5248/") };
    private CancellationTokenSource? _cts;
    private int _page = 1;
    private int _totalPages = 1;
    private const int PageSize = 50;

    public Form1()
    {
        InitializeComponent();
        Help();
    }

    private void Help()
    {
        helpProvider1.HelpNamespace = null;
        numRating.DecimalPlaces = 1;
        numRating.Increment = 0.1m;
        toolTip1.SetToolTip(loadButton, "Получить с сервера актуальный список групп");
        toolTip1.SetToolTip(cancelButton, "Прервать текущую операцию загрузки");
        toolTip1.SetToolTip(syncLoadButton, "Учебный эксперимент: блокировка интерфейса");
        toolTip1.SetToolTip(addButton, "Сохранить новую группу на сервере");
        toolTip1.SetToolTip(btnDelete, "Удалить выбранную группу из системы");
        toolTip1.SetToolTip(txtLanguage, "Название изучаемого языка, от 2 символов");
        toolTip1.SetToolTip(txtTeacher, "ФИО преподавателя группы");
        toolTip1.SetToolTip(numRating, "Средний рейтинг группы (от 1.0 до 5.0)");
        toolTip1.SetToolTip(txtLink, "Ссылка на чат или материалы группы");
        txtLanguage.PlaceholderText = "Например: Английский";
        txtTeacher.PlaceholderText = "Например: Иван Иванов";
        txtLink.PlaceholderText = "Например: https://t.me";
        helpProvider1.SetHelpString(txtLanguage, "Название изучаемого иностранного языка. От 2 до 100 символов. Например: Английский.");
        helpProvider1.SetHelpString(txtTeacher, "ФИО преподавателя, ведущего занятия в этой группе.");
        helpProvider1.SetHelpString(numRating, "Средний балл успеваемости группы по шкале от 1.0 до 5.0.");
        helpProvider1.SetHelpString(txtLink, "Электронная ссылка на чат группы или учебные материалы.");
        helpProvider1.SetHelpString(equipmentGrid, "Список учебных групп на сервере. Для обновления нажмите кнопку «Загрузить». Подробнее — в меню «Справка».");
    }

    private void ShowErrors(ValidationProblem? problem)
    {
        if (problem?.Errors is null)
            return;

        var fields = new Dictionary<string, Control>(StringComparer.OrdinalIgnoreCase)
        {
            ["Language"] = txtLanguage,
            ["Teacher"] = txtTeacher,
            ["Rating"] = numRating,
            ["Link"] = txtLink
        };

        foreach (var (field, messages) in problem.Errors)
        {
            if (fields.TryGetValue(field, out Control? control))
            {
                errorProvider1.SetError(control, string.Join(" ", messages));
            }
        }
    }

    private static string FormatErrors(ValidationProblem? problem)
    {
        if (problem?.Errors is null || problem.Errors.Count == 0)
            return "Данные не прошли проверку на сервере.";

        IEnumerable<string> messages = problem.Errors.SelectMany(pair => pair.Value);
        return "Исправьте ошибки (поля отмечены красным значком):" +
            Environment.NewLine + string.Join(Environment.NewLine, messages);
    }

    private async void loadButton_Click_1(object sender, EventArgs e)
    {
        progressBar.Visible = true;
        statusLabel.Text = "Загрузка...";
        _cts = new CancellationTokenSource();
        SetPageButtonsEnabled(false);

        try
        {
            var swNet = Stopwatch.StartNew();
            PagedResult<GroupListItem>? page = await client.GetFromJsonAsync<PagedResult<GroupListItem>>(
                $"api/groups?page={_page}&pageSize={PageSize}", _cts.Token);
            swNet.Stop();

            var items = page?.Items ?? new List<GroupListItem>();
            int total = page?.Total ?? 0;

            _totalPages = Math.Max(1, (int)Math.Ceiling(total / (double)PageSize));
            if (_page > _totalPages)
            {
                _page = _totalPages;
            }

            var swBind = Stopwatch.StartNew();
            equipmentGrid.DataSource = items;
            SetupGridHeaders();
            swBind.Stop();

            pageLabel.Text = $"Страница {_page} из {_totalPages}";
            statusLabel.Text = $"Сеть: {swNet.ElapsedMilliseconds} мс | Таблица: {swBind.ElapsedMilliseconds} мс | На странице: {items.Count} из {total}";
        }
        catch (OperationCanceledException)
        {
            statusLabel.Text = "Загрузка отменена";
        }
        catch (Exception ex)
        {
            statusLabel.Text = "Ошибка соединения";
            MessageBox.Show("Нет связи с сервером:\n" + ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
        finally
        {
            progressBar.Visible = false;
            SetPageButtonsEnabled(true);
        }
    }

    private void cancelButton_Click_1(object sender, EventArgs e)
    {
        _cts?.Cancel();
        MessageBox.Show("Загрузка отменена пользователем.", "Отмена операции", MessageBoxButtons.OK, MessageBoxIcon.Information);
    }

    private void experiment_Click_1(object sender, EventArgs e)
    {
        statusLabel.Text = "Эксперимент (блокировка)...";
        progressBar.Visible = true;
        Refresh();
        try
        {
            var uiTask = Task.Run(async () =>
            {
                var res = await client.GetAsync("api/groups?page=1&pageSize=50");
                res.EnsureSuccessStatusCode();
                var data = await res.Content.ReadFromJsonAsync<GroupsResponse>();
                equipmentGrid.Invoke(() =>
                {
                    equipmentGrid.DataSource = data?.Items;
                });
            });
            uiTask.GetAwaiter().GetResult();
            statusLabel.Text = "Готово (синхронно)";
        }
        catch (Exception ex)
        {
            statusLabel.Text = "Ошибка эксперимента";
            MessageBox.Show(ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
        finally
        {
            progressBar.Visible = false;
        }
    }

    private async Task RunBlockingUiOperationAsync()
    {
        var response = await client.GetAsync("api/groups?page=1&pageSize=50");
        response.EnsureSuccessStatusCode();
        var data = await response.Content.ReadFromJsonAsync<GroupsResponse>();
        equipmentGrid.DataSource = data?.Items;
    }

    private async void btnDelete_Click(object sender, EventArgs e)
    {
        if (equipmentGrid.SelectedRows.Count == 0)
        {
            MessageBox.Show("Выберите группу в таблице для удаления.", "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        var selectedGroup = (Group)equipmentGrid.SelectedRows[0].DataBoundItem;

        try
        {
            HttpResponseMessage response = await client.DeleteAsync($"api/groups/{selectedGroup.Id}");
            if (response.IsSuccessStatusCode)
            {
                statusLabel.Text = "Группа удалена";
                MessageBox.Show("Группа успешно удалена из системы!", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
                loadButton_Click_1(sender, e);
            }
            else
            {
                MessageBox.Show("Не удалось удалить группу с сервера.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        catch (Exception ex)
        {
            MessageBox.Show("Нет связи с сервером:\n" + ex.Message, "Ошибка соединения", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private async void addButton_Click_1(object sender, EventArgs e)
    {
        errorProvider1.Clear();

        if (string.IsNullOrWhiteSpace(txtLanguage.Text))
        {
            errorProvider1.SetError(txtLanguage, "Укажите название языка");
            txtLanguage.Focus();
            return;
        }

        var request = new
        {
            Language = txtLanguage.Text,
            Teacher = txtTeacher.Text,
            Rating = numRating.Value,
            Link = string.IsNullOrWhiteSpace(txtLink.Text) ? null : txtLink.Text
        };

        try
        {
            HttpResponseMessage response = await client.PostAsJsonAsync("api/groups", request);
            if (response.IsSuccessStatusCode)
            {
                statusLabel.Text = "Группа добавлена";
                MessageBox.Show("Новая учебная группа успешно добавлена в систему!", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
                loadButton_Click_1(sender, e);
            }
            else if (response.StatusCode == HttpStatusCode.BadRequest)
            {
                statusLabel.Text = "Данные не прошли проверку";
                ValidationProblem? problem = await response.Content.ReadFromJsonAsync<ValidationProblem>();
                ShowErrors(problem);
                MessageBox.Show(FormatErrors(problem), "Ошибка валидации", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            else if (response.StatusCode == HttpStatusCode.Conflict)
            {
                statusLabel.Text = "Группа уже существует";
                MessageBox.Show("Группа по такому языку с этим преподавателем уже существует.", "Конфликт", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            else
            {
                MessageBox.Show("Произошла ошибка при отправке данных.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        catch (Exception ex)
        {
            MessageBox.Show("Нет связи с сервером:\n" + ex.Message, "Ошибка соединения", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void userGuide_Click(object sender, EventArgs e)
    {
        string path = Path.Combine(AppContext.BaseDirectory, "Help", "index.html");
        if (!File.Exists(path))
        {
            MessageBox.Show("Файл справки не найден:\n" + path, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            return;
        }
        Process.Start(new ProcessStartInfo(path) { UseShellExecute = true });
    }

    private void about_Click(object sender, EventArgs e)
    {
        MessageBox.Show(
            "Центр языкового обучения — управление группами" + Environment.NewLine +
            $"Версия {Application.ProductVersion}" + Environment.NewLine +
            "Курсовой проект по МДК 02.01" + Environment.NewLine +
            "Автор: Чернобай А.А., группа 24-ИСП-1",
            "О программе", MessageBoxButtons.OK, MessageBoxIcon.Information);
    }

    private void SetupGridHeaders()
    {
        if (equipmentGrid.Columns[nameof(GroupListItem.Id)] is { } idCol)
            idCol.HeaderText = "№";

        if (equipmentGrid.Columns[nameof(GroupListItem.Language)] is { } langCol)
            langCol.HeaderText = "Язык";

        if (equipmentGrid.Columns[nameof(GroupListItem.Teacher)] is { } teacherCol)
            teacherCol.HeaderText = "Преподаватель";

        if (equipmentGrid.Columns[nameof(GroupListItem.Rating)] is { } ratingCol)
            ratingCol.HeaderText = "Рейтинг";
    }

    private void SetPageButtonsEnabled(bool canInteract)
    {
        prevButton.Enabled = canInteract && _page > 1;
        nextButton.Enabled = canInteract && _page < _totalPages;
    }

    private void label4_Click(object sender, EventArgs e)
    {

    }

    private void button1_Click(object sender, EventArgs e)
    {
        if (_page >= _totalPages)
            return;

        _page++;
        loadButton.PerformClick();
    }

    private void prevButton_Click(object sender, EventArgs e)
    {
        if (_page <= 1)
            return;

        _page--;
        loadButton.PerformClick();
    }
}

public class GroupsResponse
{
    public List<Group> Items { get; set; } = new();
}