package laba5;
import java.util.Scanner;

public class Square {
    private double field1;
    private double field2;

    public Square(double field1, double field2) {
        this.field1 = field1;
        this.field2 = field2;
    }

    public void setField1(double field1) {
        this.field1 = field1;
    }

    public double getField1() {
        return field1;
    }

    public void setField2(double field2) {
        this.field2 = field2;
    }

    public double getField2() {
        return field2;
    }

    public void processFields() {
        double product = field1 * field2;
        double sqrtProduct = Math.sqrt(product);
        System.out.println("Корень из произведения полей 1 и 2: " + sqrtProduct);
    }

    public static void main(String[] args) {
        Scanner scanner = new Scanner(System.in);

        System.out.print("Введите значение для поля 1: ");
        double fieldValue1 = scanner.nextDouble();

        System.out.print("Введите значение для поля 2: ");
        double fieldValue2 = scanner.nextDouble();

        Square customObject = new Square(fieldValue1, fieldValue2);
        System.out.println(customObject.toString());

        customObject.processFields();
    }
}
