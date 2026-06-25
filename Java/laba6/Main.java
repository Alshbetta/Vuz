package laba6;

import java.util.Scanner;

public class Main {
    public static void main(String[] args) {
        Note[] notes = {Note.A,Note.B,Note.C,Note.C_,Note.D,Note.D_,Note.E,Note.F,Note.F_,Note.G};
        Scanner input = new Scanner(System.in);
        Piano piano = new Piano();
        System.out.print("Вы хотите настроить пианино?(y/n): ");
        String choice = input.nextLine();
        if(choice.equals("y")) {
            System.out.print("Сколько нот вы хотите настроить? ");
            int cnt = input.nextInt();
            while (cnt-- > 0) {
                System.out.print("Какаю клавишу вы хотите поставить в соответсвие какой ноте(ее номеру)(вводяться два числа 1е номер клавиши, 2е номер ноты(нот 11)) ");
                int a = input.nextInt();
                int b = input.nextInt();
                piano.tune_key(a,notes[((b-1)%notes.length)]);
            }
        }
        System.out.println("Вы начинаете играть на пианино!!!(количество клавиш в пианино 88");
        System.out.println("Какое количество нажатий на клавишу в вашей композиции?");
        int n = input.nextInt();
        piano.play(n);
    }
}