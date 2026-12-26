using indivProject.Models;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Windows;
using System.Windows.Input;
using System.Windows.Threading;

namespace indivProject
{
    /// <summary>
    /// Логика взаимодействия для MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        private static readonly HttpClient Http = new HttpClient();
        private readonly DispatcherTimer _searchTimer;
        private List<NominatimResult> _currentSuggestions = new List<NominatimResult>();

        public MainWindow()
        {
            InitializeComponent();

            Http.DefaultRequestHeaders.UserAgent.ParseAdd("WeatherApp/1.0");

            _searchTimer = new DispatcherTimer();
            _searchTimer.Interval = TimeSpan.FromMilliseconds(500);
            _searchTimer.Tick += SearchTimer_Tick;
        }

        private async void SearchTimer_Tick(object sender, EventArgs e)
        {
            _searchTimer.Stop();
            string query = CityComboBox.Text.Trim();

            if (query.Length < 3)
                return;

            try
            {
                string geoUrl = "https://nominatim.openstreetmap.org/search?q=" +
                                Uri.EscapeDataString(query) + "&format=json&limit=5";
                string geoJson = await Http.GetStringAsync(geoUrl);

                var results = JsonConvert.DeserializeObject<NominatimResult[]>(geoJson);
                if (results != null && results.Length > 0)
                {
                    _currentSuggestions = results.ToList();

                    string currentText = CityComboBox.Text;
                    CityComboBox.ItemsSource = _currentSuggestions;
                    CityComboBox.Text = currentText;
                    CityComboBox.IsDropDownOpen = true;
                }
            }
            catch
            {
                // Игнорируем ошибки поиска
            }
        }

        private async void GetWeather_Click(object sender, RoutedEventArgs e)
        {
            CityText.Text = "Загрузка...";
            TempText.Text = "";
            WindText.Text = "";
            WeatherText.Text = "";
            HumidityText.Text = "";
            string cityQuery = CityComboBox.Text.Trim();

            if (string.IsNullOrWhiteSpace(cityQuery))
            {                
                CityText.Text = "Введите город";
                TempText.Text = "";
                WindText.Text = "";
                WeatherText.Text = "";
                HumidityText.Text = "";
                return;
            }

            try
            {
                NominatimResult place = null;

                var selected = CityComboBox.SelectedItem as NominatimResult;
                if (selected != null)
                {
                    place = selected;
                }
                else
                {
                    string geoUrl = "https://nominatim.openstreetmap.org/search?q=" +
                                    Uri.EscapeDataString(cityQuery) + "&format=json&limit=1";
                    string geoJson = await Http.GetStringAsync(geoUrl);
                    var geoResults = JsonConvert.DeserializeObject<NominatimResult[]>(geoJson);

                    if (geoResults == null || geoResults.Length == 0)
                    {
                        MessageBox.Show("Город не найден");
                        return;
                    }
                    place = geoResults[0];
                }

                double lat = double.Parse(place.Lat, System.Globalization.CultureInfo.InvariantCulture);
                double lon = double.Parse(place.Lon, System.Globalization.CultureInfo.InvariantCulture);

                string weatherUrl = "https://www.7timer.info/bin/api.pl?lon=" +
                                    lon.ToString(System.Globalization.CultureInfo.InvariantCulture) +
                                    "&lat=" +
                                    lat.ToString(System.Globalization.CultureInfo.InvariantCulture) +
                                    "&product=civil&output=json";

                string weatherJson = await Http.GetStringAsync(weatherUrl);
                var weather = JsonConvert.DeserializeObject<TimerResponse>(weatherJson);

                if (weather == null || weather.Dataseries == null || weather.Dataseries.Length == 0)
                {
                    MessageBox.Show("Не удалось получить прогноз");
                    return;
                }

                var current = weather.Dataseries[0];
                string imagePath = GetImagePath(current.Weather);
                WeatherImage.Source = new System.Windows.Media.Imaging.BitmapImage(new Uri(imagePath, UriKind.Relative));
                InlineWeatherImage.Source = WeatherImage.Source;

                CityText.Text = place.DisplayName.Split(',')[0];
                TempText.Text = "Температура: " + current.Temp2m + "°C";
                WindText.Text = "Ветер: " + current.Wind10m.Speed + " м/с (" + current.Wind10m.Direction + ")";

                WeatherText.Text = Translate(current.Weather);

                HumidityText.Text = current.Rh2m;            
            }
            catch (Exception ex)
            {
                CityText.Text = "Ошибка";
                TempText.Text = ex.Message;
                WindText.Text = "";
                WeatherText.Text = "";
                HumidityText.Text = "";
            }
        }

        public static string Translate(string code)
        {
            switch (code)
            {
                case "clearday":
                case "clearnight":
                    return "Ясно";
                case "pcloudyday":
                case "pcloudynight":
                    return "Переменная облачность";
                case "mcloudyday":
                case "mcloudynight":
                    return "Облачно";
                case "cloudyday":
                case "cloudynight":
                    return "Пасмурно";
                case "humidday":
                case "humidnight":
                    return "Влажно, дымка";
                case "lightrainday":
                case "lightrainnight":
                    return "Небольшой дождь";
                case "rainday":
                case "rainnight":
                    return "Дождь";
                case "lightsnowday":
                case "lightsnownight":
                    return "Небольшой снег";
                case "snowday":
                case "snownight":
                    return "Снег";
                case "tsday":
                case "tsnight":
                    return "Гроза";
                default:
                    return code;
            }
        }

        public static string GetImagePath(string code)
        {
            string defaultImage = "/icos/солнечно.png";

            switch (code)
            {
                case "clearday":
                case "clearnight":
                    return "/icos/солнечно.png";
                case "pcloudyday":
                case "pcloudynight":
                    return "/icos/переменная облачность.png";
                case "mcloudyday":
                case "mcloudynight":
                case "cloudyday":
                case "cloudynight":
                    return "/icos/облачно.png";
                case "humidday":
                case "humidnight":
                case "lightrainday":
                case "lightrainnight":
                case "rainday":
                case "rainnight":
                    return "/icos/дождь.png";
                case "lightsnowday":
                case "lightsnownight":
                case "snowday":
                case "snownight":
                    return "/icos/снег.png";
                case "tsday":
                case "tsnight":
                    return "/icos/гроза.png";
                default:
                    return defaultImage;
            }
        }

        private void CityComboBox_KeyUp(object sender, System.Windows.Input.KeyEventArgs e)
        {
            if (e.Key == Key.Up || e.Key == Key.Down || e.Key == Key.Enter || e.Key == Key.Escape)
                return;

            if (CityComboBox.SelectedItem != null)
            {
                var selected = CityComboBox.SelectedItem as NominatimResult;
                if (selected != null && CityComboBox.Text == selected.DisplayName)
                    return;
            }

            _searchTimer.Stop();
            _searchTimer.Start();
        }
    }
}
