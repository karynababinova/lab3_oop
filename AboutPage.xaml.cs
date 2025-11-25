namespace StudentParliamentJSON;

public partial class AboutPage : ContentPage
{
    public AboutPage()
    {
        InitializeComponent();
    }

    async void OnClose(object s, EventArgs e)
    {
        await Navigation.PopAsync();
    }
}