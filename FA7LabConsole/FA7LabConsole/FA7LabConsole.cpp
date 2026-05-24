#define _CRT_SECURE_NO_WARNINGS
#include <stdio.h>
#include <stdlib.h>
#include <string.h>
#include <conio.h>
#include <locale.h>


#define MAX_LEN 256
#define FILENAME "text.txt"


int replacedIndexes[MAX_LEN];
int replacedCount = 0;

void ClearConsole() {
	printf("\nPress any key to continue...\n");
	//_getch();
	//system("cls");
}

void InputStringToFile() {
	char str[MAX_LEN];
	printf("Enter a string: ");
	int trash;
	while ((trash = getchar()) != '\n' && trash != EOF); // очистка буфера
	fgets(str, MAX_LEN, stdin); // получаем строку из потока
	str[strcspn(str, "\n")] = '\0'; // заменяем символ новой строки - на конец строки

	FILE* f = fopen(FILENAME, "w");
	if (!f) {
		printf("Error opening file!\n");
		return;
	}
	fprintf(f, "%s", str);
	fclose(f);
	if (strlen(str) == 0) {
		printf("You didn't write anything down. File update!\n");
	}
	else {
		printf("String saved to file.\n");
	}
}

void ReadStringFromFile() {
	char str[MAX_LEN];
	FILE* f = fopen(FILENAME, "r");
	if (!f) {
		printf("Error opening file!\n");
		return;
	}
	if (fgets(str, MAX_LEN, f) != NULL) {
		printf("Read string: %s\n", str);
	}
	else {
		printf("File is empty.\n");
	}
	fclose(f);
}

void EncryptString() {
	replacedCount = 0;
	char str[MAX_LEN];
	FILE* f = fopen(FILENAME, "r");
	if (!f) {
		printf("Error opening file for reading!\n");
		return;
	}
	if (fgets(str, MAX_LEN, f) == NULL) {
		printf("File is empty.\n");
		fclose(f);
		return;
	}
	fclose(f);

	if (strncmp(str, "@ENC@", 5) == 0) {
		printf("File is already encrypted.\n");
		return;
	}

	for (int i = 0; str[i]; i++) {
		char before = str[i];
		if (str[i] == 'а') str[i] = 'ц';
		else if (str[i] == 'о') str[i] = 'ш';
		else if (str[i] == 'и') str[i] = 'щ';
		else if (str[i] == 'a') str[i] = 't';
		else if (str[i] == 'o') str[i] = 's';
		else if (str[i] == 'i') str[i] = 'h';
		if (str[i] != before) {
			replacedIndexes[replacedCount++] = i;
		}
	}

	char encrypted[MAX_LEN];
	snprintf(encrypted, MAX_LEN, "@ENC@%s", str); // маркер

	f = fopen(FILENAME, "w");
	if (!f) {
		printf("Error opening file for writing!\n");
		return;
	}
	fprintf(f, "%s", encrypted);
	fclose(f);
	printf("Encrypted.");
}

void DecryptString() {
	char str[MAX_LEN];
	FILE* f = fopen(FILENAME, "r");
	if (!f) {
		printf("Error opening file for reading!\n");
		return;
	}
	if (fgets(str, MAX_LEN, f) == NULL) {
		printf("File is empty.\n");
		fclose(f);
		return;
	}
	fclose(f);

	if (strncmp(str, "@ENC@", 5) != 0) {
		printf("File is not encrypted.\n");
		return;
	}

	char* Skip = str + 5;

	for (int j = 0;j < replacedCount; j++) {
		int i = replacedIndexes[j];
		char c = Skip[i];
		if (c == 'ц') Skip[i] = 'а';
		else if (c == 'ш') Skip[i] = 'о';
		else if (c == 'щ') Skip[i] = 'и';
		else if (c == 't') Skip[i] = 'a';
		else if (c == 's') Skip[i] = 'o';
		else if (c == 'h') Skip[i] = 'i';
	}

	f = fopen(FILENAME, "w");
	if (!f) {
		printf("Error opening file for writing!\n");
		return;
	}
	fprintf(f, "%s", Skip);
	fclose(f);
	printf("String decrypted and saved to file.\n");
}

int main() {
	setlocale(LC_CTYPE, "Rus");
	while (true) {
		printf("\nMenu:\n");
		printf("1. Enter a string and save to file\n");
		printf("2. Read string from file and print\n");
		printf("3. Encrypt string and save to file\n");
		printf("4. Decrypt string and save to file\n");
		printf("5. Exit\n");
		printf("Choose an option: ");
		int input;
		while (scanf("%d", &input) != 1) {
			printf("Syntaxes error!!!");
			int trash;
			while ((trash = getchar()) != '\n' && trash != EOF) {}
			return 0;
		}

		switch (input) {
		case 1: InputStringToFile(); break;
		case 2: ReadStringFromFile(); break;
		case 3: EncryptString(); break;
		case 4: DecryptString(); break;
		case 5: return 0;
		default: printf("Invalid choice, try again.\n"); break;
		}
		ClearConsole();
	}
	return 0;
}
