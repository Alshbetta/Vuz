package laba8;

import java.util.*;

public class Soglasnie {
    public static void main(String[] args) {
        String text = """
        Here is a thought to which I'm wholly devoted,
        The sum of all that my mind has amassed.
        Only he who has fought for life and survived,
        Has earned life and freedom at last.
        """;

        System.out.println("Text being analyzed: \n" + text);
        findConsonants(text);
    }

    public static void findConsonants(String text) {
        String[] words = text.toLowerCase().split("\\W+");
        Map<Character, Integer> consonants = new HashMap<>();

        for (String word : words) {
            Set<Character> wordConsonants = new HashSet<>();
            for (char c : word.toCharArray()) {
                if (isConsonant(c)) {
                    wordConsonants.add(c);
                }
            }

            for (char c : wordConsonants) {
                consonants.put(c, consonants.getOrDefault(c, 0) + 1);
            }
        }

        System.out.println("Буквы которые встречаются не более чем в двух словах:");
        for (Map.Entry<Character, Integer> entry : consonants.entrySet()) {
            if (entry.getValue() <= 2) {
                System.out.println(entry.getKey());
            }
        }
    }

    public static boolean isConsonant(char c) {
        return "bcdfghjklmnpqrstvwxyz".indexOf(c) != -1;
    }
}
