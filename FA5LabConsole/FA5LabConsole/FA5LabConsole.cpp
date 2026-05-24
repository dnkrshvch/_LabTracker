#define _CRT_SECURE_NO_WARNINGS
#include <conio.h>
#include <stdio.h>
#include <stdlib.h>
#include <time.h>
#include <locale.h>


void ClearConsole() {
	printf("\nPress any key to continue...\n");
	_getch();
	system("cls");
}

void CheckTaskInput(int* input) {
	while (scanf("%d", input) != 1) {

		printf("\nIT'S NOT NUMBER!!! ENTER NUMBER OF TASK.\n");
		int trash;
		while ((trash = getchar()) != '\n' && trash != EOF) {}
		printf("\nChoose task number again: ");
	}
}

void CheckInput(int* input) {
	while (scanf("%d", input) != 1) {

		printf("\nIT'S NOT NUMBER!!! ENTER SIZE OF ARRAY.\n");
		int trash;
		while ((trash = getchar()) != '\n' && trash != EOF) {}
	}
}

int InputSize(int* n, int* m) {
	printf("Enter the number of rows: ");
	CheckInput(n);
	printf("Enter the number of columns: ");
	CheckInput(m);

	if (*n <= 0 || *m <= 0) {
		printf("Rows and columns can't be negative or 0!");
		return 0;
	}

	return 1;
}

int** FillArray(int n, int m) {
	//int** arr = (int**)malloc(n * sizeof(int*));
	int** arr = new int* [n];
	if (!arr) {
		printf("Memory allocation error\n");
		return NULL;
	}
	for (int i = 0; i < n; i++) {
		//arr[i] = (int*)malloc(m * sizeof(int));
		arr[i] = new int[m];

		if (!arr[i]) {
			printf("\nMemory allocation error\n");
			for (int k = 0; k < i; k++)
				delete[] arr[k];;
			delete[] arr;
			return NULL;
		}
	}
	printf("\nEnter the elements of the array:\n");
	for (int i = 0; i < n; i++)
		for (int j = 0; j < m; j++) {
			printf("Enter [%d, %d] element: ", i, j);
			scanf("%d", &arr[i][j]);
		}

	return arr;
}

void PrintArray(int** arr, int n, int m) {
	printf("Array:\n");
	for (int i = 0; i < n; i++) {
		for (int j = 0; j < m; j++)
			printf("%d\t", arr[i][j]);
		printf("\n");
	}
}

void DeleteArray(int** arr, int n) {
	for (int i = 0; i < n; i++) {
		delete[] arr[i];
	}
	delete[] arr;
}

void Task51MinElements() {
	int n, m;

	if (!InputSize(&n, &m)) {
		return;
	}

	int** arr = FillArray(n, m);
	if (!arr) {
		printf("Array creation failed.\n");
		return;
	}
	PrintArray(arr, n, m);

	int min = arr[0][0];
	for (int i = 0; i < n; i++)
		for (int j = 0; j < m; j++)
			if (arr[i][j] < min)
				min = arr[i][j];

	printf("Minimum element: %d\n", min);
	DeleteArray(arr, n);
}

void Task52SumModules() {
	int n, m;

	if (!InputSize(&n, &m)) {
		return;
	}

	int** arr = FillArray(n, m);
	if (!arr) {
		printf("Array creation failed.\n");
		return;
	}

	PrintArray(arr, n, m);

	int sum = 0;
	int limit = n < m ? n : m; // если да, то огран. строками, иначе столбцами
	for (int i = 0; i < limit; i++) {
		int val = arr[i][i];
		sum += val < 0 ? -val : val;
	}

	printf("Sum of absolute values of main diagonal: %d\n", sum);
	DeleteArray(arr, n);
}

int main()
{
	setlocale(LC_CTYPE, "Rus");
	while (true) {
		printf("Lab 5:\n 1.Minimum element of 2D array\n 2.Sum of absolute values of main diagonal\n ");
		printf("0.Exit");
		int input;
		printf("\nChoose task number: ");
		//scanf("%d", &input);

		CheckTaskInput(&input);

		switch (input) {
		case 0: return 0;
		case 1: Task51MinElements(); break;
		case 2: Task52SumModules(); break;
		default: printf("No such option.\n"); break;
		}
		ClearConsole();
	}
	return 0;
}

