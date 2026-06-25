package laba9;

import java.util.*;
public class Main {
    public static void main(String[] args) {
        // Заполнение коллекции
        Map<String, Book> library = new HashMap<>();
        library.put("1", new Book("War and Peace", "Classic", "Leo Tolstoy"));
        library.put("2", new Book("Crime and Punishment", "Classic", "Fyodor Dostoevsky"));
        library.put("3", new Book("Pride and Prejudice", "Romance", "Jane Austen"));
        library.put("4", new Book("1984", "Dystopian", "George Orwell"));
        library.put("5", new Book("To Kill a Mockingbird", "Classic", "Harper Lee"));

        // Вывод названий книг только классического жанра, отсортированных по фамилии автора
        List<Book> classicBooks = new ArrayList<>();
        for (Book book : library.values()) {
            if (book.genre.equals("Classic")) {
                classicBooks.add(book);
            }
        }
        classicBooks.sort(Comparator.comparing(b -> b.author.split(" ")[1]));
        System.out.println("Названия книг только классического жанра, отсортированные по фамилии автора:");
        for (Book book : classicBooks) {
            System.out.println(book.title);
        }

        // Найти количество таких книг и сравнить с общим количеством книг
        int classicCount = classicBooks.size();
        int totalBooks = library.size();
        int nonClassicCount = totalBooks - classicCount;
        System.out.println("Количество классических книг: " + classicCount);
        System.out.println("Количество не-классических книг: " + nonClassicCount);
    }
}
