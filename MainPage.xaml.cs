using StudentParliamentJSON.Models;
using StudentParliamentJSON.Services;

namespace StudentParliamentJSON;

public partial class MainPage : ContentPage
{
    private readonly JsonService _json = new();
    private List<ParliamentMember> _data = new();
    private string _filePath = "";

    public MainPage()
    {
        InitializeComponent();
    }

    async void OnOpen(object s, EventArgs e)
    {
        var file = await FilePicker.PickAsync(new PickOptions
        {
            FileTypes = new FilePickerFileType(new Dictionary<DevicePlatform, IEnumerable<string>>
            {
                { DevicePlatform.WinUI, new[] { ".json" } }
            })
        });

        if (file == null)
            return;

        _filePath = file.FullPath;
        _data = _json.Load(_filePath);

        UpdateFaculties();
        ApplyFilters();
    }

    async void OnSave(object s, EventArgs e)
    {
        if (string.IsNullOrEmpty(_filePath))
        {
            await DisplayAlert("Помилка", "Спочатку відкрийте файл", "OK");
            return;
        }

        NormalizeIds();
        _json.Save(_filePath, _data);
        await DisplayAlert("OK", "Збережено", "OK");
    }

    void OnFilter(object s, EventArgs e) => ApplyFilters();

    void ApplyFilters()
    {
        var result = _data.AsEnumerable();

        var name = SearchName.Text;
        if (!string.IsNullOrWhiteSpace(name))
            result = result.Where(x =>
                x.Name.Contains(name, StringComparison.OrdinalIgnoreCase));

        var faculty = SearchFaculty.SelectedItem?.ToString();
        if (!string.IsNullOrEmpty(faculty) && faculty != "Всі")
            result = result.Where(x => x.Faculty == faculty);

        var course = SearchCourse.SelectedItem?.ToString();
        if (int.TryParse(course, out int c))
            result = result.Where(x => x.Course == c);

        var list = result.ToList();
        GridView.ItemsSource = list;
        CountLabel.Text = $"Всього: {list.Count}";
    }

    void OnClear(object s, EventArgs e)
    {
        SearchName.Text = "";
        SearchFaculty.SelectedIndex = -1;
        SearchCourse.SelectedIndex = 0;
        ApplyFilters();
    }

    void UpdateFaculties()
    {
        var faculties = new List<string> { "Всі" };
        faculties.AddRange(
            _data
                .Select(x => x.Faculty)
                .Where(x => !string.IsNullOrWhiteSpace(x))
                .Distinct()
                .OrderBy(x => x));

        SearchFaculty.ItemsSource = faculties;
    }

    void NormalizeIds()
    {
        var ordered = _data.OrderBy(x => x.Id).ToList();

        for (int i = 0; i < ordered.Count; i++)
            ordered[i].Id = i + 1;

        _data = ordered;
    }

    async void OnAdd(object s, EventArgs e)
    {
        if (string.IsNullOrEmpty(_filePath))
        {
            await DisplayAlert("Помилка", "Спочатку відкрийте JSON-файл", "OK");
            return;
        }

        var newId = _data.Any() ? _data.Max(x => x.Id) + 1 : 1;
        var member = new ParliamentMember { Id = newId };

        await Navigation.PushAsync(new EditPage(member, m =>
        {
            _data.Add(m);
            NormalizeIds();
            UpdateFaculties();
            ApplyFilters();
        }));
    }

    async void OnEdit(object s, EventArgs e)
    {
        if (string.IsNullOrEmpty(_filePath))
        {
            await DisplayAlert("Помилка", "Спочатку відкрийте JSON-файл", "OK");
            return;
        }

        var selected = GridView.SelectedItem as ParliamentMember;
        if (selected == null)
        {
            await DisplayAlert("Помилка", "Оберіть запис", "OK");
            return;
        }

        await Navigation.PushAsync(new EditPage(selected, m =>
        {
            UpdateFaculties();
            ApplyFilters();
        }));
    }

    async void OnDelete(object s, EventArgs e)
    {
        if (string.IsNullOrEmpty(_filePath))
        {
            await DisplayAlert("Помилка", "Спочатку відкрийте JSON-файл", "OK");
            return;
        }

        var selected = GridView.SelectedItem as ParliamentMember;
        if (selected == null)
            return;

        bool confirm = await DisplayAlert(
            "Видалення",
            $"Видалити {selected.Name}?",
            "Так",
            "Ні");

        if (!confirm)
            return;

        _data.Remove(selected);
        NormalizeIds();
        UpdateFaculties();
        ApplyFilters();
    }

    async void OnAbout(object s, EventArgs e)
    {
        await Navigation.PushAsync(new AboutPage());
    }
}
