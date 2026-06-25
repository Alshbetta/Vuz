package laba1;
import java.util.Scanner;
public class Main2 {
    public static void main(String[] args) {
        Scanner scanner = new Scanner(System.in);
        System.out.println("Введите число x:");
        double x = scanner.nextDouble();
        double a1 = 0.5, b1 = 4.5, z1 = Math.exp(a1 * x);
        double a2 = 0.5, b2 = 3.7, z2 = Math.exp(2 * a2 * x);
        double a3 = 0.5, b3 = 2.7, z3 = Math.exp(2.5 * a3 * x);
        double y1 = 0, y2 = 0, y3 = 0;
        if (x <= 5 * a1){
            y1 = ((2.5 * Math.pow(b1, 2)) + (a1 * x) - (4.5 * Math.cos(x * z1)));}
        else if (x > b1) {
            y1 = Math.pow((Math.pow(a1, 2) - 5.4 * x), 3) + Math.log10(z1 * x);}
        else if (x > 5 * a1 && x <= b1) {
            y1 = Math.pow(6.5 * Math.pow(b1, 2) + (a1 - Math.pow(x, 3) * z1), 0.5);}
        System.out.printf("Значение функции для первого набора: %.5f\n", y1);
        if (x <= 5 * a1){
            y2 = ((2.5 * Math.pow(b2, 2)) + (a2 * x) - (4.5 * Math.cos(x * z2)));}
        else if (x > b2) {
            y2 = Math.pow((Math.pow(a2, 2) - 5.4 * x), 3) + Math.log10(z2 * x);}
        else if (x > 5 * a2 && x <= b2) {
            y2 = Math.pow(6.5 * Math.pow(b2, 2) + (a2 - Math.pow(x, 3) * z2), 0.5);}
        System.out.printf("Значение функции для второго набора: %.5f\n", y2);
        if (x <= 5 * a3){
            y3 = ((2.5 * Math.pow(b3, 2)) + (a3 * x) - (4.5 * Math.cos(x * z3)));}
        else if (x > b3) {
            y3 = Math.pow((Math.pow(a3, 2) - 5.4 * x), 3) + Math.log10(z3 * x);}
        else if (x > 5 * a1 && x <= b3) {
            y3 = Math.pow(6.5 * Math.pow(b3, 2) + (a1 - Math.pow(x, 3) * 31), 0.5);}
        System.out.printf("Значение функции для третьего набора: %.5f\n", y3);
        }
        }
