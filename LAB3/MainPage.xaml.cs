using System.Collections.ObjectModel;

namespace LAB3
{
    public partial class MainPage : ContentPage
    {
        // Наші інструменти
        private JsonDataManager<Car> _manager = new JsonDataManager<Car>();
        private CarSearchStrategy _searchStrategy = new CarSearchStrategy();

        // Список, який бачить користувач на екрані
        public ObservableCollection<Car> ViewList { get; set; } = new ObservableCollection<Car>();

        // Змінна, щоб знати, чи ми додаємо нове, чи редагуємо старе
        private Car _editingCar = null;

        public MainPage()
        {
            InitializeComponent();
            CarsList.ItemsSource = ViewList; // Прив'язуємо список до екрану
        }

        // --- ОНОВЛЕННЯ ТАБЛИЦІ ---
        private void RefreshGrid(List<Car> data)
        {
            ViewList.Clear();
            foreach (var car in data) ViewList.Add(car);
        }

        // --- КНОПКИ МЕНЮ ---
        private async void OnLoadClicked(object sender, EventArgs e)
        {
            await _manager.LoadFromFile();
            RefreshGrid(_manager.DataList);
        }

        private async void OnSaveClicked(object sender, EventArgs e)
        {
            await _manager.SaveToFile();

            string path = Path.Combine(FileSystem.AppDataDirectory, "cars_database.json");

            // Показуємо вікно з шляхом, який можна прочитати
            await DisplayAlert("Збережено!", $"Файл лежить тут:\n{path}", "ОК");
        }

        private async void OnAboutClicked(object sender, EventArgs e)
        {
            await DisplayAlert("Про програму", "Лабораторна робота №3\nВиконав: Студент\nВаріант: Автомобілі", "ОК");
        }

        // --- КНОПКИ РЕДАГУВАННЯ (Відкривають вікно) ---

        // 1. Додати
        private void OnAddClicked(object sender, EventArgs e)
        {
            _editingCar = null; // null означає, що це новий запис

            // Очищаємо поля
            EntryBrand.Text = "";
            EntryModel.Text = "";
            EntryYear.Text = "";

            EditOverlay.IsVisible = true; // Покзуємо вікно
        }

        // 2. Редагувати
        private void OnEditClicked(object sender, EventArgs e)
        {
            var selected = CarsList.SelectedItem as Car;
            if (selected == null)
            {
                DisplayAlert("Увага", "Оберіть авто зі списку!", "ОК");
                return;
            }

            _editingCar = selected; // Запам'ятовуємо, що редагуємо саме цей запис

            // Заповнюємо поля даними вибраного авто
            EntryBrand.Text = selected.Brand;
            EntryModel.Text = selected.Model;
            EntryYear.Text = selected.Year.ToString();

            EditOverlay.IsVisible = true; // Показуємо вікно
        }

        // 3. Видалити
        private void OnDeleteClicked(object sender, EventArgs e)
        {
            var selected = CarsList.SelectedItem as Car;
            if (selected != null)
            {
                _manager.RemoveRecord(selected);
                RefreshGrid(_manager.DataList);
            }
        }

        // --- ЛОГІКА ВСЕРЕДИНІ СПЛИВАЮЧОГО ВІКНА ---

        private void OnConfirmSaveClicked(object sender, EventArgs e)
        {
            // Валідація: перевіряємо, чи введений рік є числом
            if (!int.TryParse(EntryYear.Text, out int year))
            {
                DisplayAlert("Помилка", "Рік має бути числом!", "ОК");
                return;
            }

            if (_editingCar == null)
            {
                // Створюємо НОВЕ авто
                var newCar = new Car
                {
                    Brand = EntryBrand.Text,
                    Model = EntryModel.Text,
                    Year = year
                };
                _manager.AddRecord(newCar);
            }
            else
            {
                // Оновлюємо СТАРЕ авто
                // Створюємо оновлену копію
                var updatedCar = _editingCar.Clone();
                updatedCar.Brand = EntryBrand.Text;
                updatedCar.Model = EntryModel.Text;
                updatedCar.Year = year;

                _manager.UpdateRecord(_editingCar, updatedCar);
            }

            RefreshGrid(_manager.DataList);
            EditOverlay.IsVisible = false; // Ховаємо вікно
        }

        private void OnCancelEditClicked(object sender, EventArgs e)
        {
            EditOverlay.IsVisible = false; // Просто ховаємо вікно
        }

        // --- ПОШУК ---
        private void OnSearchClicked(object sender, EventArgs e)
        {
            var paramsSearch = new SearchParams
            {
                Value = SearchEntry.Text,
                Criterion = (SearchCriterion)SearchCriterionPicker.SelectedIndex
            };

            // Викликаємо стратегію пошуку
            var filtered = _searchStrategy.Search(_manager.DataList, paramsSearch);
            RefreshGrid(filtered);
        }

        private void OnResetClicked(object sender, EventArgs e)
        {
            SearchEntry.Text = "";
            RefreshGrid(_manager.DataList);
        }
    }
}