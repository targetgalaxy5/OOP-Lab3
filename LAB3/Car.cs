namespace LAB3
{
    // Клас Автомобіля
    public class Car
    {
        public string Brand { get; set; }  // Марка
        public string Model { get; set; }  // Модель
        public int Year { get; set; }      // Рік

        // Метод для створення копії (щоб при редагуванні не псувати оригінал, поки не натиснеш "Зберегти")
        public Car Clone()
        {
            return new Car { Brand = this.Brand, Model = this.Model, Year = this.Year };
        }
    }

    // Параметри для пошуку (Enum)
    public enum SearchCriterion
    {
        ByBrand, // За маркою
        ByModel, // За моделлю
        ByYear   // За роком
    }

    // Клас, що передає параметри пошуку
    public class SearchParams
    {
        public string Value { get; set; }
        public SearchCriterion Criterion { get; set; }
    }
}