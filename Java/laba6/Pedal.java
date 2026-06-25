package laba6;

class Pedal{

    void press(){

    }
    private final Pedal_type ped_t;
    Pedal(Pedal_type a){
        ped_t = a;
    }
    Pedal_type getPedal_type(){
        return ped_t;
    }
}
