package laba6;

import java.util.Scanner;

class Piano{
    Scanner input = new Scanner(System.in);
    private final Pedal[] pedals;
    private  Key[] keys;
    Note[] notes = {Note.A,Note.A_,Note.B,Note.C,Note.C_,Note.D,Note.D_,Note.E,Note.F,Note.F_,Note.G,Note.G_};
    Piano() {
        pedals = new Pedal[3];
        keys = new Key[88];
        for(int i=0;i< keys.length;i++){
            keys[i] = new Key(notes[i%notes.length]);
        }
        pedals[0] = new Pedal(Pedal_type.LEFT);
        pedals[1] = new Pedal(Pedal_type.MIDDLE);
        pedals[2] = new Pedal(Pedal_type.RIGHT);
    }
    public void play(int n){
        while (n-->0) {
            System.out.print("Какую клавишу вы хотите нажать: ");
            int a = input.nextInt();
            keys[a - 1].press();
        }
        System.out.println("Вы закончили игру на пианино! ");
    }
    public void tune_key(int changeable_note,Note new_note){
        keys[changeable_note-1].changeNote(new_note);
    }
}
enum Note {
    A("A"),//la
    A_("A#"),//la dies
    B("B"),//si
    C("C"),// do
    C_("C#"),//do dies
    D("D"),//re
    D_("D#"),//re dies
    E("E")//mi
    ,F("F"),//fa
    F_("F#"),//fa dies
    G("G"),//sol
    G_("G#");//sol dies

    private final String name;

    Note(String name) {
        this.name = name;
    }

    @Override
    public String toString() {
        return name;
    }
}
enum Pedal_type{
    LEFT,MIDDLE,RIGHT;
}
