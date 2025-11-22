namespace GorselProgramlamaVizeOdev2;

public partial class VkiPage : ContentPage
{
    public VkiPage()
    {
        InitializeComponent();
        HesaplaVki();
    }

    private void Slider_ValueChanged(object sender, ValueChangedEventArgs e)
    {
        lblKilo.Text = $"{(int)sliderKilo.Value} kg";
        lblBoy.Text = $"{(int)sliderBoy.Value} cm";
        HesaplaVki();
    }

    private void HesaplaVki()
    {
        double kilo = sliderKilo.Value;
        double boyCm = sliderBoy.Value;
        double boyM = boyCm/100;

        double vki = kilo/(boyM * boyM);
        lblVki.Text = $"{vki:F2}";



        string durum = "";

        if (vki < 16)
        {
            durum = "Ýleri Düzeyde Zayýf";
            lblDurum.TextColor = Colors.DarkRed; 
        }
        else if (vki >= 16 && vki <= 16.99)
        {
            durum = "Orta Düzeyde Zayýf";
            lblDurum.TextColor = Colors.OrangeRed;
        }
        else if (vki >= 17 && vki <= 18.49)
        {
            durum = "Hafif Düzeyde Zayýf";
            lblDurum.TextColor = Colors.Orange;
        }
        else if (vki >= 18.50 && vki <= 24.9)
        {
            durum = "Normal Kilolu";
            lblDurum.TextColor = Colors.Green;
        }
        else if (vki >= 25 && vki <= 29.99)
        {
            durum = "Hafif Þiþman / Fazla Kilolu";
            lblDurum.TextColor = Colors.Orange;
        }
        else if (vki >= 30 && vki <= 34.99)
        {
            durum = "1. Derecede Obez";
            lblDurum.TextColor = Colors.Red;
        }
        else if (vki >= 35 && vki <= 39.99)
        {
            durum = "2. Derecede Obez";
            lblDurum.TextColor = Colors.DarkRed;
        }
        else 
        {
            durum = "3. Derecede Obez / Morbid Obez";
            lblDurum.TextColor = Colors.Black;
        }

        lblDurum.Text = $"Durum: {durum}";
    }

}
