#define _CRT_SECURE_NO_WARNINGS
#include <conio.h>
#include <stdio.h>
#include <stdlib.h>
#include <time.h>
#include <windows.h>

int InputDimensions(int* n, int* m) {
    printf("??????? ?????????? ?????: ");
    if (scanf("%d", n) != 1 || *n <= 0) {
        printf("???????? ????\n");
        return 0;
    }
    printf("??????? ?????????? ????????: ");
    if (scanf("%d", m) != 1 || *m <= 0) {
        printf("???????? ????\n");
        return 0;
    }
    return 1;
}

int** InputArray2D(int n, int m) {
    int** arr = (int**)malloc(n * sizeof(int*));
    if (!arr) {
        printf("?????? ????????? ??????.\n");
        return NULL;
    }
    for (int i = 0; i < n; i++) {
        *(arr + i) = (int*)malloc(m * sizeof(int));
        if (!*(arr + i)) {
            printf("?????? ????????? ??????.\n");
            for (int k = 0; k < i; k++) free(*(arr + k));
            free(arr);
            return NULL;
        }
    }
    printf("??????? ???????? ???????:\n");
    for (int i = 0; i < n; i++)
        for (int j = 0; j < m; j++)
            scanf("%d", *(arr + i) + j);
    return arr;
}

void PrintArray2D(int** arr, int n, int m) {
    printf("??????:\n");
    for (int i = 0; i < n; i++) {
        for (int j = 0; j < m; j++)
            printf("%d\t", *(*(arr + i) + j));
        printf("\n");
    }
}

void FreeArray2D(int** arr, int n) {
    for (int i = 0; i < n; i++) free(*(arr + i));
    free(arr);
}

void Task51MinElements() {
    int n, m;
    if (!InputDimensions(&n, &m)) return;
    int** arr = InputArray2D(n, m);
    if (!arr) return;

    PrintArray2D(arr, n, m);

    int min = **arr;
    for (int i = 0; i < n; i++)
        for (int j = 0; j < m; j++)
            if (*(*(arr + i) + j) < min)
                min = *(*(arr + i) + j);

    printf("Minimum element: %d\n", min);
    FreeArray2D(arr, n);
}

void Task52SumModules() {
    int n, m;
    if (!InputDimensions(&n, &m)) return;
    int** arr = InputArray2D(n, m);
    if (!arr) return;

    PrintArray2D(arr, n, m);

    int sum = 0;
    int limit = n < m ? n : m;
    for (int i = 0; i < limit; i++) {
        int val = *(*(arr + i) + i);
        sum += val < 0 ? -val : val;
    }
    printf("Sum of absolute values of main diagonal: %d\n", sum);

    FreeArray2D(arr, n);
}
