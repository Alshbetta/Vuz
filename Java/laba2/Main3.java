package laba2;
import java.util.Scanner;
public class Main3 {
    public static void main(String[] args) {
        Scanner scanner = new Scanner(System.in);
        System.out.println("Введите числа:");
        int max1 = 0;
        int max2 = 0;
        int number;
        while ((number = scanner.nextInt()) != 0) {
            if (number > max1) {
                max2 = max1;
                max1 = number;
            } else if (number > max2) {
                max2 = number;
            }
        }
        System.out.println(max2);
    }
}
