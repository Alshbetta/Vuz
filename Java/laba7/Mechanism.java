package laba7;

public class Mechanism extends Product {
    private int numberOfSprings;
    private int numberOfBolts;

    // Конструктор с параметрами
    public Mechanism(String name, double price, double productionTime, int numberOfSprings, int numberOfBolts) {
        super(name, price, productionTime); // Вызов конструктора базового класса
        this.numberOfSprings = numberOfSprings;
        this.numberOfBolts = numberOfBolts;
    }

    // Геттеры и сеттеры
    public int getNumberOfSprings() {
        return this.numberOfSprings;
    }

    public void setNumberOfSprings(int numberOfSprings) {
        this.numberOfSprings = numberOfSprings;
    }

    public int getNumberOfBolts() {
        return this.numberOfBolts;
    }

    public void setNumberOfBolts(int numberOfBolts) {
        this.numberOfBolts = numberOfBolts;
    }



    // Переопределение метода equals
    @Override
    public boolean equals(Object o) {
        if (this == o) return true;
        if (!(o instanceof Mechanism)) return false;
        Mechanism mechanism = (Mechanism) o;
        return getNumberOfSprings() == mechanism.getNumberOfSprings() &&
                getNumberOfBolts() == mechanism.getNumberOfBolts();
    }

    // Переопределение метода toString
    @Override
    public String toString() {
        return super.toString() + "\n" +
                "Количество пружин: " + numberOfSprings + "\n" +
                "Количество болтов: " + numberOfBolts;
    }
}