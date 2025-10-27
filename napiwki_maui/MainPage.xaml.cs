using System.Globalization;

namespace napiwki_maui
{
    public partial class MainPage : ContentPage
    {
        const double DefaultTip = 15.0;
        public MainPage()
        {
            InitializeComponent();
            TipSlider.Value = DefaultTip;
            TipPercentageLabel.Text = $"{DefaultTip:F0}%";
            TipResultLabel.Text = string.Empty;
            TotalResultLabel.Text = string.Empty;
        }

        private void TipSlider_ValueChanged(object sender, ValueChangedEventArgs e)
        {
            var percent = Math.Round(e.NewValue);
            TipPercentageLabel.Text = $"{percent}%";
        }
        private void OnCalculateTipButtonClicked(object sender, EventArgs e)
        {
            var raw = BillEntry.Text?.Trim() ?? string.Empty;
            if (string.IsNullOrWhiteSpace(raw))
            {
                ShowValidationError("Prosze wprowadzic kwote rachunku.");
                return;
            }
            
            var normalized = raw.Replace(',', '.');

            if(!double.TryParse(normalized, System.Globalization.NumberStyles.Number, CultureInfo.InvariantCulture, out double billAmount))
            {
                ShowValidationError("Nieprawidłowy format.");
                return;
            }

            if(billAmount < 0)
            {
                ShowValidationError("Kwota rachunku nie moze byc ujemna.");
                return;
            }

            var tipPercent = Math.Round(TipSlider.Value);
            var tipAmount = billAmount * (tipPercent / 100.0);
            var total = billAmount + tipAmount;

            TipResultLabel.Text = $"Napiwek: {tipAmount:F2} zł";
            TotalResultLabel.Text = $"Do zaplaty: {total:F2} zł";
        }

        private void ClearButton_Clicked(object sender, EventArgs e)
        {
            ClearFields();
        }
        private void ClearFields()
        {
            BillEntry.Text = string.Empty;
            TipSlider.Value = DefaultTip;
            TipPercentageLabel.Text = $"{DefaultTip:F0}%";
            TipResultLabel.Text = string.Empty;
            TotalResultLabel.Text = string.Empty;
        }

        private void ShowValidationError(string message)
        {
            TipResultLabel.Text = message;
            TotalResultLabel.Text = string.Empty;
        }
    }
}
