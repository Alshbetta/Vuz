package laba7;

public class Detail extends Product {
    private double length;
    private double width;

    // Конструктор с параметрами
    public Detail(String name, double price, double productionTime, double length, double width) {
        super(name, price, productionTime); // Вызов конструктора базового класса
        this.length = length;
        this.width = width;
    }

    // Геттеры и сеттеры
    public double getLength() {
        return this.length;
    }

    public void setLength(double length) {
        this.length = length;
    }

    public double getWidth() {
        return this.width;
    }

    public void setWidth(double width) {
        this.width = width;
    }



    // Переопределение метода equals
    @Override
    public boolean equals(Object o) {
        if (this == o) return true;
        if (!(o instanceof Detail)) return false;
        Detail detail = (Detail) o;
        return Double.compare(detail.getLength(), getLength()) == 0 &&
                Double.compare(detail.getWidth(), getWidth()) == 0;
    }

    // Переопределение метода toString
    @Override
    public String toString() {
        return super.toString() + "\n" +
                "Длина: " + length + " см" + "\n" +
                "Ширина: " + width + " см";
    }
}