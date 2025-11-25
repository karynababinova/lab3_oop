using StudentParliamentJSON.Models;

namespace StudentParliamentJSON;

public partial class EditPage : ContentPage
{
    private ParliamentMember _member;
    private Action<ParliamentMember> _onSave;

    public EditPage(ParliamentMember member, Action<ParliamentMember> onSave)
    {
        InitializeComponent();
        _member = member;
        _onSave = onSave;
        LoadData();
    }

    void LoadData()
    {
        LblId.Text = _member.Id.ToString();
        TxtName.Text = _member.Name;
        TxtFaculty.Text = _member.Faculty;
        TxtSpecialty.Text = _member.Specialty;
        PickerCourse.SelectedIndex = _member.Course > 0 ? _member.Course - 1 : -1;
        TxtEvent.Text = _member.EventType;
    }

    async void OnSave(object s, EventArgs e)
    {
        if (string.IsNullOrWhiteSpace(TxtName.Text))
        {
            await DisplayAlert("Помилка", "Введіть ПІБ", "OK");
            return;
        }

        if (string.IsNullOrWhiteSpace(TxtFaculty.Text))
        {
            await DisplayAlert("Помилка", "Введіть факультет", "OK");
            return;
        }

        if (string.IsNullOrWhiteSpace(TxtSpecialty.Text))
        {
            await DisplayAlert("Помилка", "Введіть спеціальність", "OK");
            return;
        }

        if (PickerCourse.SelectedIndex < 0)
        {
            await DisplayAlert("Помилка", "Оберіть курс", "OK");
            return;
        }

        if (string.IsNullOrWhiteSpace(TxtEvent.Text))
        {
            await DisplayAlert("Помилка", "Введіть тип заходу", "OK");
            return;
        }

        _member.Name = TxtName.Text.Trim();
        _member.Faculty = TxtFaculty.Text.Trim();
        _member.Specialty = TxtSpecialty.Text.Trim();
        _member.Course = PickerCourse.SelectedIndex + 1;
        _member.EventType = TxtEvent.Text.Trim();

        _onSave(_member);
        await Navigation.PopAsync();
    }

    async void OnCancel(object s, EventArgs e)
    {
        await Navigation.PopAsync();
    }
}
