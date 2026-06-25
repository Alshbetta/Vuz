package laba10;
import java.io.*;
import java.util.ArrayList;
import java.util.List;

public class Main {
    public static void main(String[] args) {
        List<Employee> employees = new ArrayList<>();
        employees.add(new Employee("Иванов", "Инженер", "Бакалавр", "01.01.2010", "Мужской"));
        employees.add(new Employee("Петров", "Менеджер", "Магистр", "01.01.2012", "Мужской"));
        employees.add(new Employee("Кузнецов", "Инженер", "Среднее", "07.01.2011", "Мужской"));
        employees.add(new Employee("Курцин", "Инженер", "Кандидат наук", "05.03.2010", "Мужской"));
        employees.add(new Employee("Смирнова", "Менеджер", "Магистр", "02.03.2014", "Женский"));
        employees.add(new Employee("Попов", "Оператор", "Бакалавр", "01.01.2010", "Мужской"));
        employees.add(new Employee("Соколов", "Инженер", "Среднее", "01.01.2010", "Мужской"));
        employees.add(new Employee("Семенов", "Звукорежесер", "Бакалавр", "01.01.2010", "Мужской"));
        employees.add(new Employee("Филипчик", "Инженер", "Кандидат наук", "01.01.2010", "Женский"));
        employees.add(new Employee("Лебедев", "Инженер", "Бакалавр", "01.01.2010", "Мужской"));
        employees.add(new Employee("Михайлов", "Инженер", "Среднее", "01.01.2010", "Мужской"));
        employees.add(new Employee("Васильев", "Инженер", "Бакалавр", "01.01.2010", "Мужской"));
        employees.add(new Employee("Морозов", "Инженер", "Среднее", "01.01.2010", "Мужской"));
        employees.add(new Employee("Федоров", "Инженер", "Бакалавр", "01.01.2010", "Мужской"));


        try (ObjectOutputStream outputStream = new ObjectOutputStream(new BufferedOutputStream(new FileOutputStream("employees.dat")))) {
            for (Employee employee : employees) {
                outputStream.writeObject(employee);
            }
        } catch (IOException e) {
            e.printStackTrace();
        }

        // Чтение и вывод информации о сотрудниках, работающих на должности инженеров без высшего образования
        try (ObjectInputStream inputStream = new ObjectInputStream(new BufferedInputStream(new FileInputStream("employees.dat")))) {
            System.out.println("Сотрудники, работающие на должности инженеров, но не имеющие высшего образования:");
            while (true) {
                Employee employee = (Employee) inputStream.readObject();
                if (employee.getPosition().equals("Инженер") && !employee.getEducation().equals("Магистр") && !employee.getEducation().equals("Кандидат наук") && !employee.getEducation().equals("Бакалавр")) {
                    System.out.println(employee);
                }
            }
        } catch (EOFException e) {
            // Конец файла
        } catch (IOException | ClassNotFoundException e) {
            e.printStackTrace();
        }
    }
}
