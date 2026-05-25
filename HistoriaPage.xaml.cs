namespace MauiAppHotel;

public partial class HistoriaPage : ContentPage
{
    public HistoriaPage()
    {
        InitializeComponent();
    }

    private async void Voltar_Clicked(object sender, EventArgs e)
    {
        await Navigation.PopAsync();
    }
}