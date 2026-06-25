package laba4;
import java.util.Arrays;
public class Main5 {
    public static void main(String[] args) {
        int[][] matrix = {
                {1, 2, 3},
                {2, 3, 1},
                {1, 3, 2},
                {4, 5, 6}
        };

        int n = matrix[0].length;
        int[] a = new int[n];
        for (int i = 0; i < n; i++) {
            a[i] = matrix[0][i];
        }
        sortArray(a);
        int count = 0;


        for (int i = 1; i < matrix.length; i++) {
            int[] b = new int[n];
            for (int j = 0; j < n; j++) {
                b[j] = matrix[i][j];
            }
            sortArray(b);


            boolean c = true;
            for (int j = 0; j < n; j++) {
                if (a[j] != b[j]) {
                    c = false;
                    break;
                }
            }

            if (c) {
                count++;
            }
        }

        System.out.println("Количество строк, похожих на первую строку: " + count);
    }

    private static void sortArray(int[] arr) {
        int n = arr.length;
        for (int i = 0; i < n - 1; i++) {
            for (int j = 0; j < n - i - 1; j++) {
                if (arr[j] > arr[j + 1]) {
                    int temp = arr[j];
                    arr[j] = arr[j + 1];
                    arr[j + 1] = temp;
                }
            }
        }
    }
}
