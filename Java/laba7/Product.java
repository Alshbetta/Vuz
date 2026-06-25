package laba7;

public abstract class Product {  //Базовый класс изделие
    private static int count = 0;
    private double price;
    private double productionTime;
    private String name; // Добавлен параметр name

    // Конструктор по умолчанию
    public Product() {
        count++;
    }

    // Конструктор с параметрами
    public Product(String name, double price, double productionTime) {
        this.price = price;
        this.productionTime = productionTime;
        this.name = name; // Инициализация параметра name
        count++;
    }

    // Геттеры и сеттеры
    public double getPrice() {
        return this.price;
    }

    public void setPrice(double price) {
        this.price = price;
    }

    public double getProductionTime() {
        return this.productionTime;
    }

    public void setProductionTime(double productionTime) {
        this.productionTime = productionTime;
    }

    // Геттер и сеттер для параметра name
    public String getName() {
        return this.name;
    }

    public void setName(String name) {
        this.name = name;
    }

    public static int getCount() {
        return count;
    }

    // Переопределение метода equals
    @Override
    public boolean equals(Object o) {
        if (this == o) return true;
        if (!(o instanceof Product)) return false;
        Product product = (Product) o;
        return Double.compare(product.getPrice(), getPrice()) == 0 &&
                Double.compare(product.getProductionTime(), getProductionTime()) == 0 &&
                getName().equals(product.getName()); // Добавлена проверка на равенство параметра name
    }

    // Переопределение метода toString
    @Override
    public String toString() {
        return "Вами создан объект со следующими параметрами:\n" +
                "Цена: " + price + " Рублей" + "\n" +
                "Время производства: " + productionTime + " Часов" + "\n" +
                "Название: " + name; // Добавлен вывод параметра name
    }
}
