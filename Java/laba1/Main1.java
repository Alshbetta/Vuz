package laba1;
import java.util.Scanner;
public class Main1 {
    public static void main(String[] args) {
        Scanner scanner = new Scanner(System.in);
        System.out.println("Введите первое число:");
        int num1 = scanner.nextInt();
        System.out.println("Введите второе число:");
        int num2 = scanner.nextInt();
        System.out.println("Введите третье число:");
        int num3 = scanner.nextInt();
        int sum;
        if (num1 >= num2 && num1 >= num3) {
            sum = num1;
            if (num2 >= num3) {
                sum += num2;
            } else {
                sum += num3;
            }
        } else if (num2 >= num1 && num2 >= num3) {
            sum = num2;
            if (num1 >= num3) {
                sum += num1;
            } else {
                sum += num3;
            }
        } else {
            sum = num3;
            if (num1 >= num2) {
                sum += num1;
            } else {
                sum += num2;
            }
        }
        System.out.println("Сумма двух наибольших чисел: " + sum);
    }
}
