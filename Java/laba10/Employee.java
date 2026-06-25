package laba10;
import java.io.Serializable;

public class Employee implements Serializable {
    private String surname;
    private String position;
    private String education;
    private String hireDate;
    private String gender;

    public Employee(String surname, String position, String education, String hireDate, String gender) {
        this.surname = surname;
        this.position = position;
        this.education = education;
        this.hireDate = hireDate;
        this.gender = gender;
    }

    public String toString() {
        return "Employee{" +
                "surname='" + surname + '\'' +
                ", position='" + position + '\'' +
                ", education='" + education + '\'' +
                ", hireDate='" + hireDate + '\'' +
                ", gender='" + gender + '\'' +
                '}';
    }

    public String getPosition() {
        return position;
    }

    public String getEducation() {
        return education;
    }
}

