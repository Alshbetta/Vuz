package laba5;
import java.util.Scanner;
public class Main {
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

