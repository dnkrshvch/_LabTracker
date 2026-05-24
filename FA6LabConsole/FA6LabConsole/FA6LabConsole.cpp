#define _CRT_SECURE_NO_WARNINGS
#include <iostream>
#include <cstring>
#include <string> 
#include <ctype.h>
#include <locale.h>

char* StringToEdit(const char* Array, int SizeOfArr)
{
	char* result = new char[100];
	int index = 0;

	if (SizeOfArr > 8) {
		for (int i = 0; i < SizeOfArr; i++) {
			if (!isalpha((char)Array[i])) {
				result[index++] = Array[i];
			}
		}
		result[index] = '\0';
		return result;
	}
	else {
		strcpy(result, Array);
		return result;
	}
}

int main()
{
	setlocale(LC_ALL, ".1251");
	char* stroka = new char[100];
	printf("Enter string:\n");
	fgets(stroka, 100, stdin);

	stroka[strcspn(stroka, "\n")] = '\0';

	int LengthOfStroka = strlen(stroka);

	if (LengthOfStroka == 0) {
		printf("Error of reading string\n");
		exit(0);
	}

	char* ResultArray = StringToEdit(stroka, LengthOfStroka);

	printf("Ishodnaya stroka: %s\n", stroka);
	printf("Preobrazovanaya stroka: %s\n", ResultArray);

	delete[] stroka;
	delete[] ResultArray; // динамический - очищаем
	return 0;
}

