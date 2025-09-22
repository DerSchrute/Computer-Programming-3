
interface Vehicle {
    void Start();
    void Drive();
    void Stop();
}


class Car implements Vehicle {
    private String name;

    Car(String name) {
        this.name = name;
    }

    public void Start() {
        System.out.println(this.name + " is Starting");
    }

    public void Drive() {
        System.out.println(this.name + " is Driving");
    }

    public void Stop() {
        System.out.println(this.name + " is Stopping");
    }
}


class Bike implements Vehicle {
    private String name;

    Bike(String name) {
        this.name = name;
    }

    public void Start() {
        System.out.println(this.name + " is Starting");
    }

    public void Drive() {
        System.out.println(this.name + " is Driving");
    }

    public void Stop() {
        System.out.println(this.name + " is Stopping");
    }
}


class Truck implements Vehicle {
    private String name;

    Truck(String name) {
        this.name = name;
    }

    public void Start() {
        System.out.println(this.name + " is Starting");
    }

    public void Drive() {
        System.out.println(this.name + " is Driving");
    }

    public void Stop() {
        System.out.println(this.name + " is Stopping");
    }
}


public class MainProgram {
    public static void main(String[] args) {
        Vehicle[] vehicles = new Vehicle[3];
        vehicles[0] = new Car("Car");
        vehicles[1] = new Bike("Bike");
        vehicles[2] = new Truck("Truck");

        
        for (Vehicle v : vehicles) {
            v.Start();
            v.Drive();
            v.Stop();
            System.out.println();
        }
    }
}

