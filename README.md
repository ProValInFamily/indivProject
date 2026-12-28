# indivProject — погодное приложение на WPF

![.NET Framework](https://img.shields.io/badge/.NET%20Framework-4.8-512BD4?logo=dotnet&logoColor=white) ![C#](https://img.shields.io/badge/C%23-WPF-239120?logo=csharp&logoColor=white) ![WPF](https://img.shields.io/badge/UI-WPF-0078D4?logo=windows&logoColor=white) ![Newtonsoft.Json](https://img.shields.io/badge/Newtonsoft.Json-13.0.4-2B2B2B) ![Nominatim](https://img.shields.io/badge/Geocoding-OpenStreetMap%20Nominatim-7EBC6F?logo=openstreetmap&logoColor=white) ![7Timer](https://img.shields.io/badge/Forecast-7Timer!-1E90FF)

> Настольное приложение для просмотра текущей погоды в выбранном городе.
> Поиск города с подсказками через OpenStreetMap Nominatim и прогноз через открытый API 7Timer!.

---

## Содержание

- [О проекте](#о-проекте)
- [Возможности](#возможности)
- [Технологический стек](#технологический-стек)
- [Архитектура](#архитектура)
- [Структура проекта](#структура-проекта)
- [Запуск](#запуск)
- [Известные ограничения](#известные-ограничения)
- [Автор](#автор)

---

## О проекте

**indivProject** — учебный индивидуальный проект: WPF-приложение, которое показывает текущую погоду по названию города.

Пользователь вводит город, приложение:

1. находит координаты через **Nominatim (OpenStreetMap)**;
2. запрашивает текущие погодные данные через **7Timer! API**;
3. выводит температуру, ветер, влажность, описание и подходящую иконку.

Все используемые API — открытые, без ключей и регистрации.

---

## Возможности

- **Поиск города с автодополнением**
  - запросы к Nominatim отправляются с задержкой **500 мс** после последнего нажатия клавиши (`DispatcherTimer`), чтобы не нагружать API;
  - показываются до **5** подсказок; можно выбрать вариант из списка или просто нажать «Узнать погоду».
- **Текущая погода**
  - температура (`temp2m`), влажность (`rh2m`), ветер (скорость и направление), погодные условия;
  - коды 7Timer! переводятся на русский язык («Ясно», «Переменная облачность», «Дождь», «Гроза» и т. д.);
  - для каждого типа погоды подбирается своя иконка из папки `icos/`.
- **Обработка ошибок**
  - пустой ввод, город не найден, недоступность API — пользователю выводится понятное сообщение.
- **Корректные HTTP-запросы**
  - задан `User-Agent: WeatherApp/1.0` (требование Nominatim);
  - координаты передаются в инвариантной культуре (`InvariantCulture`).

---

## Технологический стек

| Слой | Технологии |
|---|---|
| Язык | C# |
| Платформа | .NET Framework 4.8 |
| UI | WPF (XAML), `BitmapImage`, `DispatcherTimer` |
| HTTP | `System.Net.Http.HttpClient` (один статический экземпляр) |
| JSON | `Newtonsoft.Json` 13.0.4 |
| Геокодирование | [Nominatim (OpenStreetMap)](https://nominatim.openstreetmap.org/) |
| Погода | [7Timer!](https://www.7timer.info/) (`product=civil`, `output=json`) |
| Среда | Visual Studio 2022 |

---

## Архитектура

Приложение одноконное, построено на code-behind (без MVVM): интерфейс `MainWindow` напрямую вызывает методы получения данных и обновляет элементы.

```mermaid
sequenceDiagram
    actor U as Пользователь
    participant W as MainWindow
    participant N as Nominatim (OSM)
    participant T as 7Timer!
    U->>W: Ввод города (CityComboBox)
    W->>W: Debounce 500 мс (DispatcherTimer)
    W->>N: GET /search?q=...&format=json&limit=5
    N-->>W: Подсказки (display_name, lat, lon)
    U->>W: «Узнать погоду»
    W->>T: GET /bin/api.pl?lon=..&lat=..&product=civil&output=json
    T-->>W: dataseries[0] (temp2m, rh2m, wind10m, weather)
    W->>W: Translate(weather), GetImagePath(weather)
    W-->>U: Температура, ветер, влажность, описание, иконка
```

### Модели (`Models/`)

| Класс | Назначение |
|---|---|
| `NominatimResult` | ответ геокодера: `display_name`, `lat`, `lon` |
| `TimerResponse` | корневой ответ 7Timer!: массив `dataseries` |
| `TimerData` | один срез прогноза: `temp2m`, `rh2m`, `wind10m`, `weather` |
| `WindInfo` | ветер: `direction`, `speed` |

### Ключевые методы `MainWindow`

| Метод | Что делает |
|---|---|
| `SearchTimer_Tick` | отложенный запрос подсказок Nominatim |
| `GetWeather_Click` | основной сценарий: геокодирование → запрос погоды → отрисовка |
| `Translate(string code)` | перевод кода погоды 7Timer! в русское описание |
| `GetImagePath(string code)` | выбор иконки по коду погоды |
| `CityComboBox_KeyUp` | перезапуск таймера-дебаунса при вводе |

---

## Структура проекта

```text
indivProject/
├── App.xaml(.cs)              # точка входа приложения
├── MainWindow.xaml(.cs)       # интерфейс и вся логика погодного приложения
├── Models/
│   ├── NominatimResult.cs     # DTO ответа Nominatim
│   ├── TimerResponse.cs       # DTO ответа 7Timer!
│   ├── TimerData.cs           # срез погоды
│   └── WindInfo.cs            # направление и скорость ветра
├── icos/                      # иконки погоды (солнечно, дождь, снег, гроза и др.)
├── Properties/                # AssemblyInfo, ресурсы, настройки
├── packages.config            # NuGet-пакеты
├── indivProject.csproj
└── indivProject.sln
```

---

## Запуск

### Требования
- Windows 10/11;
- Visual Studio 2022 с рабочей нагрузкой **«Разработка классических приложений .NET»**;
- .NET Framework 4.8;
- доступ в интернет (Nominatim и 7Timer!).

### Шаги
1. Клонировать репозиторий:
   ```bash
   git clone https://github.com/ProValInFamily/indivProject.git
   ```
2. Открыть `indivProject.sln` в Visual Studio 2022.
3. Восстановить NuGet-пакеты.
4. Нажать **F5**.

### Как пользоваться
1. Введите название города (минимум 3 символа) — появятся подсказки.
2. Выберите город из списка или оставьте введённый текст.
3. Нажмите **«Узнать погоду»**.
4. На экране появятся город, температура, ветер, влажность, описание и иконка.

---

## Известные ограничения

- Показывается только **текущий** срез погоды (первый элемент `dataseries`), без прогноза на несколько дней.
- Нет MVVM и автоматических тестов — вся логика в code-behind `MainWindow`.
- Приложение зависит от внешних API; при их недоступности выводится сообщение об ошибке.
- В `packages.config` указан пакет `WeatherApp` 3.0.0, который в коде не используется (запросы выполняются напрямую через `HttpClient`).

---

## Автор

**Валера Проць** (GitHub: [@ProValInFamily](https://github.com/ProValInFamily)) — индивидуальный учебный проект.
