using System.Text.Json;

namespace LAB3
{
    // --- 1. Логіка Пошуку (Стратегія) ---
    public interface ISearchStrategy<T>
    {
        List<T> Search(List<T> data, SearchParams parameters);
    }

    public class CarSearchStrategy : ISearchStrategy<Car>
    {
        public List<Car> Search(List<Car> data, SearchParams parameters)
        {
            if (string.IsNullOrWhiteSpace(parameters.Value))
                return data;

            var val = parameters.Value.ToLower();

            // LINQ ЗАПИТИ
            return parameters.Criterion switch
            {
                SearchCriterion.ByBrand => data.Where(x => x.Brand.ToLower().Contains(val)).ToList(),
                SearchCriterion.ByModel => data.Where(x => x.Model.ToLower().Contains(val)).ToList(),
                SearchCriterion.ByYear => data.Where(x => x.Year.ToString().Contains(val)).ToList(),
                _ => data
            };
        }
    }

    // --- 2. Менеджер Даних (JSON) ---
    public class JsonDataManager<T>
    {
        private string _filePath;
        public List<T> DataList { get; set; } = new List<T>();

        // Завантаження файлу
        public async Task LoadFromFile()
        {
            try
            {
                var result = await FilePicker.Default.PickAsync();
                if (result != null)
                {
                    _filePath = result.FullPath;
                    string json = await File.ReadAllTextAsync(_filePath);
                    DataList = JsonSerializer.Deserialize<List<T>>(json) ?? new List<T>();
                }
            }
            catch (Exception)
            {
                DataList = new List<T>(); // Якщо помилка або файл пустий
            }
        }

        // Збереження файлу
        public async Task SaveToFile()
        {
            if (string.IsNullOrEmpty(_filePath))
            {
                // Зберігаємо у папку документів, якщо файл ще не вибрано
                _filePath = Path.Combine(FileSystem.AppDataDirectory, "cars_database.json");
            }

            var options = new JsonSerializerOptions { WriteIndented = true };
            string json = JsonSerializer.Serialize(DataList, options);
            await File.WriteAllTextAsync(_filePath, json);
        }

        // CRUD операції
        public void AddRecord(T item) => DataList.Add(item);

        public void RemoveRecord(T item) => DataList.Remove(item);

        public void UpdateRecord(T oldItem, T newItem)
        {
            int index = DataList.IndexOf(oldItem);
            if (index != -1) DataList[index] = newItem;
        }
    }
}