namespace GorselProgramlamaVizeOdev2;

    public partial class RenkPage : ContentPage
{
    public RenkPage()
    {
        InitializeComponent();
        GuncelleRenk();
    }

    private void Slider_ValueChanged(object sender, ValueChangedEventArgs e)
    {
        lblRed.Text = ((int)sliderRed.Value).ToString();
        lblGreen.Text = ((int)sliderGreen.Value).ToString();
        lblBlue.Text = ((int)sliderBlue.Value).ToString();
        GuncelleRenk();
    }

    private void GuncelleRenk()
    {
        int r = (int)sliderRed.Value;
        int g = (int)sliderGreen.Value;
        int b = (int)sliderBlue.Value;

        string renkKod = $"#{r:X2}{g:X2}{b:X2}";
        lblRenkKodu.Text = renkKod;

        this.BackgroundColor = Color.FromRgb(r, g, b);
    }

    private async void ButtonKopyala_Clicked(object sender, EventArgs e)
    {
        await Clipboard.SetTextAsync(lblRenkKodu.Text);
        await DisplayAlert("Kopyalandý", lblRenkKodu.Text, "OK");
    }

    private void ButtonRastgele_Clicked(object sender, EventArgs e)
    {
        Random rnd = new Random();
        sliderRed.Value = rnd.Next(0, 256);
        sliderGreen.Value = rnd.Next(0, 256);
        sliderBlue.Value = rnd.Next(0, 256);
    }
}
