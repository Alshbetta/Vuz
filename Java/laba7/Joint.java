package laba7;

public class Joint extends Product {
    private double lubricantVolume;
    private double tensionCoefficient;

    // Конструктор с параметрами
    public Joint(String name, double price, double productionTime, double lubricantVolume, double tensionCoefficient) {
        super(name, price, productionTime); // Вызов конструктора базового класса
        this.lubricantVolume = lubricantVolume;
        this.tensionCoefficient = tensionCoefficient;
    }

    // Геттеры и сеттеры
    public double getLubricantVolume() {
        return lubricantVolume;
    }

    public void setLubricantVolume(double lubricantVolume) {
        this.lubricantVolume = lubricantVolume;
    }

    public double getTensionCoefficient() {
        return tensionCoefficient;
    }

    public void setTensionCoefficient(double tensionCoefficient) {
        this.tensionCoefficient = tensionCoefficient;
    }

    // Переопределение метода toString
    @Override
    public String toString() {
        return super.toString() + "\n" +
                "Объем смазки: " + lubricantVolume + " мл" + "\n" +
                "Коэффициент натяжения: " + tensionCoefficient;
    }
}