#define _CRT_SECURE_NO_WARNINGS
#include <conio.h>
#include <stdio.h>
#include <stdlib.h>
#include <time.h>
#include <windows.h>



void ClearConsole() {
	printf("\nPress any key to continue...\n");
	_getch();
	system("cls");
}

void CheckTaskInput(int* input) {
	while (scanf("%d", input) != 1) {

		printf("IT'S NOT NUMBER!!!\n");
		int trash;
		while ((trash = getchar()) != '\n' && trash != EOF) {}
		printf("Choose task number again: ");
	}
}
void CheckInput(int* M) {
	while (scanf("%d", M) != 1) {
		printf("IT'S NOT NUMBER!!!");
		int trash;
		while ((trash = getchar()) != '\n' && trash != EOF) {}
		printf("Enter only number: ");
	}
}

void FillArray(int* arr, int M) {
	for (int i = 0; i < M; i++) {
		printf("Enter [%d] elements: ", i);
		// arr[i] = rand();
		/*while (scanf("%d", &arr[i]) != 1) {
			printf("IT'S NOT NUMBER!!!");
			int trash;
			while ((trash = getchar()) != '\n' && trash != EOF) {}
			printf("Try again: ");
		}*/
		CheckInput(&arr[i]);
	}
}

void PrintArray(int* arr, int size) {
	for (int i = 0; i < size; i++) {
		printf("%d\t", arr[i]);
	}
}

int CountPositive(int* arr, int M) {
	int count = 0;
	for (int i = 0; i < M; i++) {
		if (*(arr + i) > 0)
			count++;
	}
	return count;
}

void Task41PositiveCompare() {
	int M;
	printf("Enter the size of the arrays: ");
	CheckInput(&M);

	//if (M <= 0) {
	//    printf("Array size must be positive number.\n");
	//    return;
	//}

	int* arrA = (int*)malloc(M * sizeof(int));
	int* arrB = (int*)malloc(M * sizeof(int));

	if (!arrA || !arrB) {
		printf("Memory allocation error.\n");
		free(arrA);
		free(arrB);
		return;
	}

	printf("Enter elements of array A\n");
	FillArray(arrA, M);

	printf("Enter elements of array B\n");
	FillArray(arrB, M);

	int posA = CountPositive(arrA, M);
	int posB = CountPositive(arrB, M);

	printf("\nThe array with fewer positive elements:\n");

	if (posA < posB) {
		printf("\n--- ARRAY A with %d positive elements ---\n", posA);
		PrintArray(arrA, M);
		printf("\n--- ARRAY B with %d positive elements ---\n", posB);
		PrintArray(arrB, M);
	}
	else if (posB < posA) {
		printf("\n--- ARRAY B with %d positive elements ---\n", posB);
		PrintArray(arrB, M);
		printf("\n--- ARRAY A with %d positive elements ---\n", posA);
		PrintArray(arrA, M);
	}
	else {
		printf("Both arrays have the same number of positive elements: %d and %d.\n", posA, posB);
	}

	free(arrA);
	free(arrB);
}

int LastZeroIndex(int* arr, int size) {
	int idx = -1;
	for (int i = size - 1; i >= 0; i--) {
		if (arr[i] == 0)
			return i;
	}
	return idx;
}

int SumAfterIndex(int* arr, int size, int index) {
	int sum = 0;
	for (int i = index + 1; i < size; i++) {
		sum += *(arr + i);
	}
	return sum;
}

void Task42SumAfterLastZero() {
	int M;
	printf("Enter the size of the array: ");
	CheckInput(&M);

	if (M <= 0) {
		printf("SIZE CAN'T BE NEGATIVE OR 0!!!");
		return;
	}

	//int* arrA = (int*)malloc(M * sizeof(int));
	int* arrA = new int[M];
	if (!arrA) {
		printf("Memory allocation error.\n");
		return;
	}

	printf("Enter the elements of array A:\n");
	FillArray(arrA, M);

	int lastZero = LastZeroIndex(arrA, M);

	if (lastZero == -1) {
		printf("No zero elements found. The task has no solution.\n");
		delete[]arrA;
		return;
	}

	int sum = SumAfterIndex(arrA, M, lastZero);
	printf("\nThe sum of elements after the last zero: %d\n", sum);

	delete[]arrA;
}

int SortedArrayBubble(int* arr, int size) {
	int counter = 0;
	int temp = 0;
	for (int i = 0; i < size - 1; i++) {
		for (int j = 0; j < size - i - 1; j++) {
			if (arr[j] > arr[j + 1]) {
				temp = arr[j];
				arr[j] = arr[j + 1];
				arr[j + 1] = temp;
				counter++;
			}
		}
	}
	return counter;
}

int QuickSort(int* arr, int left, int right) {
	if (left >= right) return 0;

	int pivot = arr[(left + right) / 2];
	int i = left;
	int j = right;
	int counter = 0;

	while (i < j) {
		while (arr[i] < pivot) i++;
		while (arr[j] > pivot) j--;

		if (i <= j) {
			int temp = arr[i];
			arr[i] = arr[j];
			arr[j] = temp;
			counter++;
			i++;
			j--;
		}
	}

	counter += QuickSort(arr, left, j);
	counter += QuickSort(arr, i, right);

	return counter;
}

void Task3Sorted() {
	int size;
	printf("Enter the size of the array: ");
	CheckInput(&size);

	if (size <= 0) {
		printf("SIZE CAN'T BE NEGATIVE OR 0!!!");
		return;
	}

	int* array = new int[size];
	if (!array) {
		printf("Memory allocation error.\n");
		return;
	}
	printf("Enter the elements of array A:\n");
	FillArray(array, size);

	printf("\nArray before sorted: ");
	PrintArray(array, size);
	printf("\n");

	int* arrayBubble = new int[size];
	int* arrayQuick = new int[size];
	for (int i = 0; i < size; i++) {
		arrayBubble[i] = array[i];
		arrayQuick[i] = array[i];
	}

	int countBuble = SortedArrayBubble(arrayBubble, size);
	printf("\nBubbleSort. Array after sorted (chislo iteratciy = %d): ", countBuble);
	PrintArray(arrayBubble, size);

	int countQuick = QuickSort(arrayQuick, 0, size - 1);
	printf("\nQuickSort. Array after sorted (chislo iteratciy = %d): ", countQuick);
	PrintArray(arrayQuick, size);

	delete[]array;
	delete[]arrayBubble;
	delete[]arrayQuick;
}

int main() {
	while (true) {
		printf("Lab 4:\n 1. The array with fewer positive elements.\n 2. The sum of elements after the last zero\n 3. Sorted Array\n 0. Exit");

		int input;
		printf("\nChoose task number: ");
		/*scanf("%d", &input);*/
		CheckTaskInput(&input);

		switch (input) {
		case 0:
			return 0;
		case 1:
			Task41PositiveCompare();
			break;
		case 2:
			Task42SumAfterLastZero();
			break;
		case 3:
			Task3Sorted();
			break;
		default:
			printf("No such option.\n");
			break;
		}

		ClearConsole();
	}

	return 0;
}
