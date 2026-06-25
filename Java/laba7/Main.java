package laba7;
import java.util.HashMap;
import java.util.Scanner;

public class Main {
    public static void main(String[] args) {
        Scanner scanner = new Scanner(System.in);
        HashMap<String, Product> products = new HashMap<>();

        while (true) {
            System.out.println("Выберите действие: 1-создать новый объект, 2-редактировать существующий объект, 3-завершить работу");
            String action = scanner.nextLine();

            switch (action) {
                case "1":
                    System.out.println("Введите тип продукта (1-Detail, 2-Joint, 3-Mechanism):");
                    String productType = scanner.nextLine();
                    System.out.println("Введите имя продукта:");
                    String name = scanner.nextLine();
                    System.out.println("Введите цену (в рублях):");
                    double price = scanner.nextDouble();
                    scanner.nextLine();
                    System.out.println("Введите время производства (в часах):");
                    double productionTime = scanner.nextDouble();
                    scanner.nextLine();

                    switch (productType) {
                        case "1":
                            System.out.println("Введите длину (см):");
                            double length = scanner.nextDouble();
                            scanner.nextLine();
                            System.out.println("Введите ширину (см):");
                            double width = scanner.nextDouble();
                            scanner.nextLine();
                            Detail detail = new Detail(name, price, productionTime, length, width);
                            products.put(name, detail);
                            System.out.println(detail);
                            break;

                        case "2":
                            System.out.println("Введите объем смазки (мл):");
                            double lubricantVolume = scanner.nextDouble();
                            scanner.nextLine();
                            System.out.println("Введите коэффициент натяжения:");
                            double tensionCoefficient = scanner.nextDouble();
                            scanner.nextLine();
                            Joint joint = new Joint(name, price, productionTime, lubricantVolume, tensionCoefficient);
                            products.put(name, joint);
                            System.out.println(joint);
                            break;

                        case "3":
                            System.out.println("Введите количество пружин:");
                            int numberOfSprings = scanner.nextInt();
                            scanner.nextLine();
                            System.out.println("Введите количество болтов:");
                            int numberOfBolts = scanner.nextInt();
                            scanner.nextLine();
                            Mechanism mechanism = new Mechanism(name, price, productionTime, numberOfSprings, numberOfBolts);
                            products.put(name, mechanism);
                            System.out.println(mechanism);
                            break;

                        default:
                            System.out.println("Неизвестный тип продукта.");
                            break;
                    }
                    break;
                case "2":
                    if (products.isEmpty()) {
                        System.out.println("Объекты пока не созданы.");
                        break;
                    }
                    System.out.println("Введите имя продукта для редактирования:");
                    String productName = scanner.nextLine();
                    Product product = products.get(productName);
                    if (product != null) {
                        System.out.println("Выберите параметр для редактирования (0 для пропуска) : 1-Цена, 2-Время производства");
                        String parameter = scanner.nextLine();
                        switch (parameter) {
                            case "0":
                                break;
                            case "1":
                                System.out.println("Введите новую цену:");
                                price = scanner.nextDouble();
                                product.setPrice(price);
                                break;
                            case "2":
                                System.out.println("Введите новое время производства:");
                                productionTime = scanner.nextDouble();
                                product.setProductionTime(productionTime);
                                break;
                            default:
                                System.out.println("Неизвестный параметр.");
                                break;
                        }

                        // Проверка типа продукта и редактирование специфических параметров
                        if (product instanceof Detail) {
                            Detail detail = (Detail) product;
                            System.out.println("Выберите параметр для редактирования (0 для пропуска): 3-Длина, 4-Ширина");
                            parameter = scanner.nextLine();
                            switch (parameter) {
                                case "3":
                                    System.out.println("Введите новую длину:");
                                    double length = scanner.nextDouble();
                                    scanner.nextLine();
                                    detail.setLength(length);
                                    break;
                                case "4":
                                    System.out.println("Введите новую ширину:");
                                    double width = scanner.nextDouble();
                                    scanner.nextLine();
                                    detail.setWidth(width);
                                    break;
                                default:
                                    System.out.println("Неизвестный параметр.");
                                    break;
                            }
                        } else if (product instanceof Joint) {
                            Joint joint = (Joint) product;
                            System.out.println("Выберите параметр для редактирования (0 для пропуска) : 3-Объем смазки, 4-Коэффициент натяжения");
                            parameter = scanner.nextLine();
                            switch (parameter) {
                                case "3":
                                    System.out.println("Введите новый объем смазки:");
                                    double lubricantVolume = scanner.nextDouble();
                                    scanner.nextLine();
                                    joint.setLubricantVolume(lubricantVolume);
                                    break;
                                case "4":
                                    System.out.println("Введите новый коэффициент натяжения:");
                                    double tensionCoefficient = scanner.nextDouble();
                                    scanner.nextLine();
                                    joint.setTensionCoefficient(tensionCoefficient);
                                    break;
                                default:
                                    System.out.println("Неизвестный параметр.");
                                    break;
                            }
                        } else if (product instanceof Mechanism) {
                            Mechanism mechanism = (Mechanism) product;
                            System.out.println("Выберите параметр для редактирования (0 для пропуска) : 3-Количество пружин, 4-Количество болтов");
                            parameter = scanner.nextLine();
                            switch (parameter) {
                                case "3":
                                    System.out.println("Введите новое количество пружин:");
                                    int numberOfSprings = scanner.nextInt();
                                    scanner.nextLine();
                                    mechanism.setNumberOfSprings(numberOfSprings);
                                    break;
                                case "4":
                                    System.out.println("Введите новое количество болтов:");
                                    int numberOfBolts = scanner.nextInt();
                                    scanner.nextLine();
                                    mechanism.setNumberOfBolts(numberOfBolts);
                                    break;
                                default:
                                    System.out.println("Неизвестный параметр.");
                                    break;
                            }
                        }

                        System.out.println("Продукт после редактирования:");
                        System.out.println(product);
                    } else {
                        System.out.println("Продукт с таким именем не найден.");
                    }
                    break;



                case "3":
                    System.out.println("Завершение работы.");
                    scanner.close();
                    return;

                default:
                    System.out.println("Неизвестное действие.");
                    break;
            }
        }
    }
}