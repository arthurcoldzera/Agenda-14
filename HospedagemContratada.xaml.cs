namespace MauiAppHotel.Views;

public partial class HospedagemContratada : ContentPage
{
    public HospedagemContratada(
     string suite,
     int adultos,
     int criancas,
     DateTime checkin,
     DateTime checkout,
     double total)
    {
        InitializeComponent();

        lbl_suite.Text = $"Suíte: {suite}";

        lbl_adultos.Text = $"Adultos: {adultos}";

        lbl_criancas.Text = $"Crianças: {criancas}";

        lbl_checkin.Text = $"Check-in: {checkin:dd/MM/yyyy}";

        lbl_checkout.Text = $"Check-out: {checkout:dd/MM/yyyy}";

        int dias = (checkout - checkin).Days;

        if (dias <= 0)
            dias = 1;

        lbl_dias.Text = $"Diárias: {dias}";

        lbl_total.Text = $"Valor Total: R$ {total:F2}";
    }
private async void Button_Clicked(object sender, EventArgs e)
    {
        await Navigation.PopAsync();
    }
}