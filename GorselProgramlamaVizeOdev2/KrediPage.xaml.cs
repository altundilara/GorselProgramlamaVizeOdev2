using System;
using Microsoft.Maui.Controls;

namespace GorselProgramlamaVizeOdev2
{
    public partial class KrediPage : ContentPage
    {
        public KrediPage()
        {
            InitializeComponent();
            sliderVade.Value = 12; 
            lblVade.Text = $"{(int)sliderVade.Value} Ay";
        }

        private void SliderVade_ValueChanged(object sender, ValueChangedEventArgs e)
        {
            int vade = (int)Math.Round(e.NewValue);
            lblVade.Text = $"{vade} Ay";
        }

        private void ButtonHesapla_Clicked(object sender, EventArgs e)
        {
            lblSonuc.Text = "";

            if (pickerKrediTuru.SelectedItem == null)
            {
                lblSonuc.Text = "Lütfen kredi türünü seçiniz.";
                return;
            }

            if (string.IsNullOrWhiteSpace(entryTutar.Text))
            {
                lblSonuc.Text = "Lütfen kredi tutarýný giriniz.";
                return;
            }

            if (string.IsNullOrWhiteSpace(entryFaiz.Text))
            {
                lblSonuc.Text = "Lütfen faiz oranýný giriniz.";
                return;
            }

            if (!double.TryParse(entryTutar.Text, out double tutar) || tutar <= 0)
            {
                lblSonuc.Text = "Geçerli bir kredi tutarý giriniz.";
                return;
            }

            if (!double.TryParse(entryFaiz.Text, out double oran) || oran <= 0)
            {
                lblSonuc.Text = "Geçerli bir faiz oraný giriniz.";
                return;
            }

            int vade = (int)sliderVade.Value;
            if (vade < 1)
            {
                lblSonuc.Text = "Vade en az 1 ay olmalýdýr.";
                return;
            }

            double KKDF = 0, BSMV = 0;
            switch (pickerKrediTuru.SelectedItem.ToString())
            {
                case "Ýhtiyaç Kredisi":
                    KKDF = 0.15;
                    BSMV = 0.10;
                    break;
                case "Konut Kredisi":
                    KKDF = 0;
                    BSMV = 0;
                    break;
                case "Taþýt Kredisi":
                    KKDF = 0.15;
                    BSMV = 0.05;
                    break;
                case "Ticari Kredi":
                    KKDF = 0;
                    BSMV = 0.05;
                    break;
            }

            double brutFaiz = (oran + (oran * BSMV) + (oran * KKDF)) / 100;

            double taksit = (Math.Pow(1 + brutFaiz, vade) * brutFaiz) / (Math.Pow(1 + brutFaiz, vade) - 1) * tutar;
            double toplamOdeme = taksit * vade;

            lblSonuc.Text = $"Aylýk Taksit: {taksit:F2} TL\nToplam Geri Ödeme: {toplamOdeme:F2} TL";
        }
    }
}

