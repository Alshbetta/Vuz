package laba6;


class Key{
    private Note note;
    void press() {
        System.out.println("Вы слышите ноту "+this.getA().toString());
    }
    public void setA(Note new_a){
        note = new_a;
    }
    Key(Note a){
        this.note = a;
    }
    Note getA(){
        return note;
    }
    void changeNote(Note a){
        this.note=a;
    }
}

