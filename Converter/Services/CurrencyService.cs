using System.Collections.ObjectModel;
using Converter.Models;
using Flurl.Http;
using System.Text.Json;

namespace Converter.Services
{
    public class CurrencyService
    {
        private static readonly string CacheFolder = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments), "ConverterCache");

        public static async Task<(ObservableCollection<Valute>? Currencies, DateTime ActualDate)> GetCurrencyRatesAsync(DateTime date)
        {
            var dateKey = date.ToString("yyyy-MM-dd");
            var cacheFile = Path.Combine(CacheFolder, $"{dateKey}.json");

            if (File.Exists(cacheFile))
            {
                try
                {
                    var json = await File.ReadAllTextAsync(cacheFile);
                    var cached = JsonSerializer.Deserialize<CachedData>(json);
                    if (cached != null)
                    {
                        return (new ObservableCollection<Valute>(cached.Currencies), cached.ActualDate);
                    }
                }
                catch { }
            }

            var currencies = new ObservableCollection<Valute>();

            while (currencies.Count == 0)
            {
                try
                {
                    string url;
                    if (date >= DateTime.Today)
                    {
                        url = "https://www.cbr-xml-daily.ru/daily_json.js";
                        date = DateTime.Today;
                    }
                    else
                    {
                        url = $"https://www.cbr-xml-daily.ru/archive/{date.Year}/{date.Month:D2}/{date.Day:D2}/daily_json.js";
                    }

                    var res = await url.GetJsonAsync<CurrencyResponse>();

                    if (res != null && res.Valute != null)
                    {
                        foreach (var valute in res.Valute.Values)
                            currencies.Add(valute);

                        currencies.Add(new Valute
                        {
                            CharCode = "RUB",
                            Name = "Российский рубль",
                            Nominal = 1,
                            Value = 1
                        });

                        try
                        {
                            Directory.CreateDirectory(CacheFolder);
                            var cacheData = new CachedData
                            {
                                Currencies = currencies.ToList(),
                                ActualDate = date
                            };
                            var jsonToSave = JsonSerializer.Serialize(cacheData);
                            await File.WriteAllTextAsync(cacheFile, jsonToSave);
                        }
                        catch { }
                        return (currencies, date);
                    }
                }
                catch (FlurlHttpException ex) when (ex.StatusCode == 404)
                {
                    date = date.AddDays(-1);
                }
                catch { }
            }
            return (null, DateTime.Today);
        }

        private class CachedData
        {
            public List<Valute>? Currencies { get; set; }
            public DateTime ActualDate { get; set; }
        }
    }
}