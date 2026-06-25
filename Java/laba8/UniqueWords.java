package laba8;
import java.util.regex.Matcher;
import java.util.regex.Pattern;
import java.util.LinkedHashSet;

public class UniqueWords {
    public static void main(String[] args) {
        String input = "aries, latin, norse, aries, leant, latin, nails, rinse, stole, toner. ";
        Pattern pattern = Pattern.compile("\\b(\\w{1,5})\\b");
        Matcher matcher = pattern.matcher(input);

        LinkedHashSet<String> uniqueWords = new LinkedHashSet<>();
        LinkedHashSet<String> repeatedWords = new LinkedHashSet<>();
        while (matcher.find()) {
            String word = matcher.group(1);
            if (!uniqueWords.contains(word)) {
                uniqueWords.add(word);
            } else {
                repeatedWords.add(word);
            }
        }

        uniqueWords.removeAll(repeatedWords);

        System.out.println("Уникальные слова, встречающиеся по одному разу:");
        for (String word : uniqueWords) {
            System.out.println(word);
        }
    }
}