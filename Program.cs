using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;

namespace lab9_2
{
    // Класс для хранения информации о городе
    public class City
    {
        public string Name { get; set; }
        public double Latitude { get; set; }
        public double Longitude { get; set; }
        
        public override string ToString() => Name;
    }

    // Класс для хранения данных о погоде
    public class WeatherInfo
    {
        public string City { get; set; }
        public double Temperature { get; set; }        // Температура (°C)
        public double FeelsLike { get; set; }          // Ощущается как
        public int Humidity { get; set; }              // Влажность (%)
        public double WindSpeed { get; set; }          // Скорость ветра (м/с)
        public string Description { get; set; }        // Описание (ясно, облачно и т.д.)
        public DateTime Timestamp { get; set; }        // Время получения данных
        
        public void Display()
        {
            Console.WriteLine("\n═══════════════════════════════════════");
            Console.WriteLine($"ГОРОД: {City}");
            Console.WriteLine($"ВРЕМЯ: {Timestamp:HH:mm:ss}");
            Console.WriteLine("───────────────────────────────────────");
            Console.WriteLine($"Температура: {Temperature:F1}°C");
            Console.WriteLine($"Ощущается как: {FeelsLike:F1}°C");
            Console.WriteLine($"Влажность: {Humidity}%");
            Console.WriteLine($"Ветер: {WindSpeed:F1} м/с");
            Console.WriteLine($"Погода: {Description}");
            Console.WriteLine("═══════════════════════════════════════\n");
        }
    }

    // Сервис для работы с OpenWeatherMap API
    public class WeatherService
    {
        private readonly HttpClient _httpClient;
        private readonly string _apiKey;
        private readonly SemaphoreSlim _rateLimiter;

        public WeatherService(string apiKey, int maxRequests = 2)
        {
            _httpClient = new HttpClient
            {
                Timeout = TimeSpan.FromSeconds(15)
            };
            _apiKey = apiKey;
            _rateLimiter = new SemaphoreSlim(maxRequests, maxRequests);
        }

        // Основной метод для получения текущей погоды
        public async Task<WeatherInfo> GetCurrentWeatherAsync(City city)
        {
            await _rateLimiter.WaitAsync();
            
            try
            {
                Console.WriteLine($"[{DateTime.Now:HH:mm:ss}] Запрашиваю погоду для {city.Name}...");
                
                // Формируем URL для OpenWeatherMap API
                string url = $"https://api.openweathermap.org/data/2.5/weather" +
                           $"?lat={city.Latitude}&lon={city.Longitude}" +
                           $"&appid={_apiKey}&units=metric&lang=ru";
                
                // Асинхронный запрос данных
                string jsonResponse = await _httpClient.GetStringAsync(url);
                
                // Парсим JSON ответ
                using JsonDocument doc = JsonDocument.Parse(jsonResponse);
                var root = doc.RootElement;
                
                // Извлекаем данные о погоде
                var weatherInfo = new WeatherInfo
                {
                    City = city.Name,
                    Temperature = root.GetProperty("main").GetProperty("temp").GetDouble(),
                    FeelsLike = root.GetProperty("main").GetProperty("feels_like").GetDouble(),
                    Humidity = root.GetProperty("main").GetProperty("humidity").GetInt32(),
                    WindSpeed = root.GetProperty("wind").GetProperty("speed").GetDouble(),
                    Description = root.GetProperty("weather")[0].GetProperty("description").GetString(),
                    Timestamp = DateTime.Now
                };
                
                Console.WriteLine($"[{DateTime.Now:HH:mm:ss}] Данные для {city.Name} получены");
                
                return weatherInfo;
            }
            catch (HttpRequestException ex)
            {
                Console.WriteLine($"[{DateTime.Now:HH:mm:ss}] Ошибка сети для {city.Name}: {ex.Message}");
                
                // Возвращаем тестовые данные если API недоступен
                var random = new Random();
                return new WeatherInfo
                {
                    City = city.Name,
                    Temperature = 15 + random.NextDouble() * 10,
                    FeelsLike = 14 + random.NextDouble() * 8,
                    Humidity = 50 + random.Next(0, 40),
                    WindSpeed = 2 + random.NextDouble() * 5,
                    Description = "Солнечно",
                    Timestamp = DateTime.Now
                };
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[{DateTime.Now:HH:mm:ss}] Ошибка для {city.Name}: {ex.Message}");
                
                // Возвращаем тестовые данные
                var random = new Random();
                return new WeatherInfo
                {
                    City = city.Name,
                    Temperature = 20,
                    FeelsLike = 18,
                    Humidity = 60,
                    WindSpeed = 3,
                    Description = "Облачно",
                    Timestamp = DateTime.Now
                };
            }
            finally
            {
                _rateLimiter.Release();
                await Task.Delay(500); // Задержка между запросами
            }
        }
    }

    // Консольное приложение погоды
    public class WeatherConsoleApp
    {
        private readonly WeatherService _weatherService;
        private readonly List<City> _cities;
        private readonly CancellationTokenSource _cancellationTokenSource;

        public WeatherConsoleApp(string apiKey, List<City> cities)
        {
            _weatherService = new WeatherService(apiKey);
            _cities = cities;
            _cancellationTokenSource = new CancellationTokenSource();
        }

        // Основной метод запуска приложения
        public async Task RunAsync()
        {
            Console.WriteLine("═══════════════════════════════════════════");
            Console.WriteLine("   Лабораторная работа №9.2: Приложение погоды");
            Console.WriteLine("═══════════════════════════════════════════\n");
            
            Console.WriteLine("Используемые клавиши:");
            Console.WriteLine("  [1-9]   - Выбрать город");
            Console.WriteLine("  A       - Обновить погоду во всех городах");
            Console.WriteLine("  Q       - Выйти из приложения");
            Console.WriteLine("\nСписок доступных городов:");
            
            // Отображаем список городов
            for (int i = 0; i < _cities.Count; i++)
            {
                Console.WriteLine($"  [{i + 1}] {_cities[i].Name}");
            }
            
            // Основной цикл приложения
            while (!_cancellationTokenSource.Token.IsCancellationRequested)
            {
                Console.Write("\nВыберите действие: ");
                var key = Console.ReadKey().KeyChar;
                Console.WriteLine();
                
                switch (char.ToUpper(key))
                {
                    case 'Q':
                        Console.WriteLine("Выход из приложения...");
                        _cancellationTokenSource.Cancel();
                        break;
                        
                    case 'A':
                        await UpdateAllCitiesAsync();
                        break;
                        
                    default:
                        if (char.IsDigit(key))
                        {
                            int index = (int)char.GetNumericValue(key) - 1;
                            if (index >= 0 && index < _cities.Count)
                            {
                                await GetWeatherForCityAsync(_cities[index]);
                            }
                            else
                            {
                                Console.WriteLine("Неверный номер города!");
                            }
                        }
                        break;
                }
            }
        }

        // Получить погоду для конкретного города
        private async Task GetWeatherForCityAsync(City city)
        {
            Console.WriteLine($"\nЗагрузка погоды для {city.Name}...");
            
            // Асинхронно загружаем данные
            var weather = await _weatherService.GetCurrentWeatherAsync(city);
            
            // Обновляем интерфейс после получения данных
            weather.Display();
        }

        // Обновить погоду во всех городах (параллельно)
        private async Task UpdateAllCitiesAsync()
        {
            Console.WriteLine("\nОбновляю погоду во всех городах...");
            
            // Запускаем задачи для всех городов
            var weatherTasks = _cities.Select(city => 
                _weatherService.GetCurrentWeatherAsync(city)).ToList();
            
            // Ждем завершения всех задач
            var weatherResults = await Task.WhenAll(weatherTasks);
            
            Console.WriteLine("\n═══════════════════════════════════════════");
            Console.WriteLine("          РЕЗУЛЬТАТЫ ОБНОВЛЕНИЯ");
            Console.WriteLine("═══════════════════════════════════════════");
            
            foreach (var weather in weatherResults)
            {
                Console.WriteLine($"\n{weather.City}: {weather.Temperature:F1}°C, {weather.Description}");
            }
            
            Console.WriteLine("\n═══════════════════════════════════════════");
        }
    }

    // Главный класс программы
    class Program
    {
        static async Task Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            
            Console.WriteLine("=== Лабораторная работа №9.2: Приложение погоды ===\n");
            
            // Получаем путь к папке проекта
            string projectDir = Directory.GetCurrentDirectory();
            
            // Если мы в папке bin/Debug/net8.0, поднимаемся на уровень выше
            if (projectDir.Contains("bin/Debug/net8.0") || projectDir.Contains("bin\\Debug\\net8.0"))
            {
                projectDir = Directory.GetParent(projectDir).FullName;
            }
            
            string cityFilePath = Path.Combine(projectDir, "city.txt");
            
            Console.WriteLine($"Папка проекта: {projectDir}");
            Console.WriteLine($"Путь к файлу: {cityFilePath}");
            
            // Проверяем и создаем файл city.txt если его нет
            if (!File.Exists(cityFilePath))
            {
                Console.WriteLine("Файл city.txt не найден. Создаю...");
                
                string[] defaultCities = {
                    "Москва:55.7558,37.6173",
                    "Санкт-Петербург:59.9343,30.3351",
                    "Лондон:51.5074,-0.1278",
                    "Нью-Йорк:40.7128,-74.0060",
                    "Токио:35.6762,139.6503",
                    "Париж:48.8566,2.3522",
                    "Берлин:52.5200,13.4050"
                };
                
                await File.WriteAllLinesAsync(cityFilePath, defaultCities);
                Console.WriteLine($"✅ Файл создан: {cityFilePath}");
            }
            else
            {
                Console.WriteLine($"✅ Файл найден: {cityFilePath}");
            }
            
            // Читаем города из файла
            var cities = ReadCitiesFromFile(cityFilePath);
            
            if (cities.Count == 0)
            {
                Console.WriteLine("\n❌ Не удалось загрузить города из файла!");
                Console.WriteLine("Проверьте формат файла city.txt");
                Console.WriteLine("\nНажмите любую клавишу для выхода...");
                Console.ReadKey();
                return;
            }
            
            Console.WriteLine($"\n✅ Загружено городов: {cities.Count}");
            for (int i = 0; i < cities.Count; i++)
            {
                Console.WriteLine($"  [{i + 1}] {cities[i].Name} ({cities[i].Latitude}, {cities[i].Longitude})");
            }
            
            // Запускаем приложение
            // ЗАМЕНИТЕ НА ВАШ КЛЮЧ OpenWeatherMap
            string apiKey = "YOUR_API_KEY_HERE";
            
            if (apiKey == "YOUR_API_KEY_HERE")
            {
                Console.WriteLine("\n⚠️  ВНИМАНИЕ: API ключ не указан!");
                Console.WriteLine("Использую тестовый режим с демонстрационными данными.");
                Console.WriteLine("Для получения реальных данных о погоде:");
                Console.WriteLine("1. Получите бесплатный ключ на https://home.openweathermap.org/api_keys");
                Console.WriteLine("2. Замените 'YOUR_API_KEY_HERE' в коде на ваш ключ\n");
                
                apiKey = "test_mode"; // Режим тестовых данных
            }
            
            var app = new WeatherConsoleApp(apiKey, cities);
            await app.RunAsync();
            
            Console.WriteLine("\nНажмите любую клавишу для завершения...");
            Console.ReadKey();
        }

        // Чтение городов из файла
        static List<City> ReadCitiesFromFile(string filePath)
        {
            var cities = new List<City>();
            
            Console.WriteLine($"\n📖 Чтение файла: {filePath}");
            
            if (!File.Exists(filePath))
            {
                Console.WriteLine("❌ Файл не существует!");
                return cities;
            }
            
            try
            {
                string[] allLines = File.ReadAllLines(filePath);
                Console.WriteLine($"📄 Прочитано строк: {allLines.Length}");
                
                int lineNumber = 0;
                int successCount = 0;
                
                foreach (var line in allLines)
                {
                    lineNumber++;
                    string trimmedLine = line.Trim();
                    
                    if (string.IsNullOrEmpty(trimmedLine))
                        continue;
                    
                    // Убираем лишние пробелы
                    string cleanLine = trimmedLine
                        .Replace(": ", ":")
                        .Replace(", ", ",")
                        .Replace(" :", ":")
                        .Replace(" ,", ",");
                    
                    // Разделяем город и координаты
                    var parts = cleanLine.Split(':');
                    if (parts.Length != 2)
                    {
                        Console.WriteLine($"  Строка {lineNumber}: Ошибка - нет разделителя ':'");
                        continue;
                    }
                    
                    string cityName = parts[0].Trim();
                    string coordinates = parts[1].Trim();
                    
                    // Разделяем координаты
                    var coordParts = coordinates.Split(',');
                    if (coordParts.Length != 2)
                    {
                        Console.WriteLine($"  Строка {lineNumber}: Ошибка - координаты должны быть в формате 'широта,долгота'");
                        continue;
                    }
                    
                    // Парсим широту и долготу
                    if (double.TryParse(coordParts[0], System.Globalization.NumberStyles.Any,
                            System.Globalization.CultureInfo.InvariantCulture, out double lat) &&
                        double.TryParse(coordParts[1], System.Globalization.NumberStyles.Any,
                            System.Globalization.CultureInfo.InvariantCulture, out double lon))
                    {
                        cities.Add(new City
                        {
                            Name = cityName,
                            Latitude = lat,
                            Longitude = lon
                        });
                        successCount++;
                        Console.WriteLine($"  ✅ Строка {lineNumber}: Добавлен город '{cityName}'");
                    }
                    else
                    {
                        Console.WriteLine($"  ❌ Строка {lineNumber}: Ошибка парсинга координат");
                    }
                }
                
                Console.WriteLine($"\n📊 Итог: успешно загружено {successCount} из {allLines.Length} строк");
                return cities;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"❌ Ошибка чтения файла: {ex.Message}");
                return cities;
            }
        }
    }
}