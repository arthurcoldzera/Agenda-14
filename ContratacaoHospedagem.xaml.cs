using MauiAppHotel.Views;

namespace MauiAppHotel;

public partial class ContratacaoHospedagem : ContentPage
{
    int adultos = 1;
    int criancas = 0;

    public ContratacaoHospedagem()
    {
        InitializeComponent();

        pck_quarto.Items.Add("Suíte Solteiro");
        pck_quarto.Items.Add("Suíte Casal");
        pck_quarto.Items.Add("Suíte Premium");

        pck_quarto.SelectedIndex = 0;
    }

    private void AumentarAdultos_Clicked(object sender, EventArgs e)
    {
        adultos++;
        lblAdultos.Text = adultos.ToString();
    }

    private void DiminuirAdultos_Clicked(object sender, EventArgs e)
    {
        if (adultos > 1)
        {
            adultos--;
            lblAdultos.Text = adultos.ToString();
        }
    }

    private void AumentarCriancas_Clicked(object sender, EventArgs e)
    {
        criancas++;
        lblCriancas.Text = criancas.ToString();
    }

    private void DiminuirCriancas_Clicked(object sender, EventArgs e)
    {
        if (criancas > 0)
        {
            criancas--;
            lblCriancas.Text = criancas.ToString();
        }
    }

    private async void Button_Clicked(object sender, EventArgs e)
    {
        string suite = pck_quarto.SelectedItem.ToString();

        DateTime checkin = dt_checkin.Date ?? DateTime.Now;
        DateTime checkout = dt_checkout.Date ?? DateTime.Now;

        int dias = (checkout - checkin).Days;

        if (dias <= 0)
            dias = 1;

        double valor = 0;

        switch (suite)
        {
            case "Suíte Solteiro":
                valor = 120;
                break;

            case "Suíte Casal":
                valor = 180;
                break;

            case "Suíte Premium":
                valor = 300;
                break;
        }

        double total = valor * dias;

        await Navigation.PushAsync(
            new HospedagemContratada(
                suite,
                adultos,
                criancas,
                checkin,
                checkout,
                total
            )
        );
    }
}