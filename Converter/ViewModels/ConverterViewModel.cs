using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using Converter.Models;
using Converter.Services;

namespace Converter.ViewModels
{
    public class ConverterViewModel : INotifyPropertyChanged
    {
        private bool _isUpdating;
        private bool _isLoading;

        private DateTime date = DateTime.Today;
        private ObservableCollection<Valute> currencies = new ObservableCollection<Valute>();
        private string v1 = "";
        private string v2 = "";
        private Valute? selectedInCode;
        private Valute? selectedOutCode;

        public ConverterViewModel()
        {
            _isLoading = true;
            LoadAsync();
        }

        private async Task LoadAsync()
        {
            Date = Preferences.Get("Date", DateTime.Today);
            Value1 = Preferences.Get("Value1", "");
            Value2 = Preferences.Get("Value2", "");

            await LoadCurrencies();
            _isLoading = false;
        }

        public DateTime Date
        {
            get { return date; }
            set
            {
                if (date != value)
                {
                    date = value;
                    LoadCurrencies();
                    OnPropertyChanged();
                    OnPropertyChanged(nameof(DateText));
                }
            }
        }

        public string DateText
        {
            get { return "Курс найден на: " + date.ToString("D"); }
        }

        public ObservableCollection<Valute> Currencies
        {
            get { return currencies; }
            set
            {
                if (currencies != value)
                {
                    currencies = value;
                    OnPropertyChanged();
                }
            }
        }

        public string Value1
        {
            get { return v1; }
            set
            {
                if (v1 != value)
                {
                    v1 = value;
                    OnPropertyChanged();
                    UpdateValue2FromValue1();
                }
            }
        }

        public string Value2
        {
            get { return v2; }
            set
            {
                if (v2 != value)
                {
                    v2 = value;
                    OnPropertyChanged();
                    UpdateValue1FromValue2();
                }
            }
        }

        public Valute? SelectedInCode
        {
            get { return selectedInCode; }
            set
            {
                if (selectedInCode != value)
                {
                    selectedInCode = value;
                    OnPropertyChanged();
                    UpdateValue2FromValue1();
                }
            }
        }

        public Valute? SelectedOutCode
        {
            get { return selectedOutCode; }
            set
            {
                if (selectedOutCode != value)
                {
                    selectedOutCode = value;
                    OnPropertyChanged();
                    UpdateValue2FromValue1();
                }
            }
        }

        private void UpdateValue2FromValue1()
        {
            if (_isUpdating) return;

            _isUpdating = true;

            if (string.IsNullOrWhiteSpace(v1))
            {
                Value2 = string.Empty;
            }
            else if (decimal.TryParse(v1.Replace(",", "."), out decimal val1) 
                && SelectedInCode != null && SelectedOutCode != null)
            {
                try
                {
                    decimal result = val1 * SelectedInCode.Rate / SelectedOutCode.Rate;
                    decimal val2 = Math.Round(result, 4);
                    Value2 = val2.ToString();
                }
                catch { }
            }
            _isUpdating = false;
        }

        private void UpdateValue1FromValue2()
        {
            if (_isUpdating) return;

            _isUpdating = true;

            if (string.IsNullOrWhiteSpace(v2))
            {
                Value1 = string.Empty;
            }
            else if (decimal.TryParse(v2.Replace(",", "."), out decimal val2) 
                && SelectedInCode != null && SelectedOutCode != null)
            {
                try
                {
                    decimal result = val2 * SelectedInCode.Rate / SelectedOutCode.Rate;
                    decimal val1 = Math.Round(result, 4);
                    Value1 = val1.ToString();
                }
                catch { }
            }
            _isUpdating = false;
        }

        private async Task LoadCurrencies()
        {
            var result = await CurrencyService.GetCurrencyRatesAsync(Date);

            if (result.Currencies != null)
            {
                Currencies = result.Currencies;
                date = result.ActualDate;

                if (SelectedOutCode == null && SelectedInCode == null)
                {
                    var outCode = Preferences.Get("SelectedOutCode", "");
                    var inCode = Preferences.Get("SelectedInCode", "");

                    if (!string.IsNullOrEmpty(outCode) && !string.IsNullOrEmpty(inCode))
                    {
                        SelectedOutCode = Currencies.FirstOrDefault(c => c.CharCode == outCode);
                        SelectedInCode = Currencies.FirstOrDefault(c => c.CharCode == inCode);
                    }
                }
                OnPropertyChanged(nameof(DateText));
            }
        }

        public void SaveState()
        {
            Preferences.Set("Date", Date);
            Preferences.Set("Value1", Value1 ?? "");
            Preferences.Set("Value2", Value2 ?? "");
            Preferences.Set("SelectedInCode", (SelectedInCode == null ? "" : SelectedInCode.CharCode));
            Preferences.Set("SelectedOutCode", (SelectedOutCode == null ? "" : SelectedOutCode.CharCode));
        }

        public event PropertyChangedEventHandler? PropertyChanged;
        public void OnPropertyChanged([CallerMemberName] string propertyName = "")
        {
            if (!_isLoading)
            {
                SaveState();
            }
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}