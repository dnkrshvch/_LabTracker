#define _CRT_SECURE_NO_WARNINGS
#include <stdio.h>
#include <stdlib.h>
#include <string.h>
#include <conio.h>
#include <ctype.h>

#define FILENAME "students.dat"
#define MAX_STUDENTS 100
#define BASE_SCHOLARSHIP 150.0

struct FIO {
	char surname[50];
	char name[50];
};

struct Student {
	int ID;
	int group;
	FIO fio;
	int math;
	int eng;
	int phys;
	char social[4];
	double aver;
	double scholarship;
};

void ClearConsole() {
	printf("\nPress any key to continue...\n");
	_getch();
	system("cls");
}

void CheckInput(int* input) {
	while (scanf("%d", input) != 1) {
		printf("IT'S NOT NUMBER!!!");
		int trash;
		while ((trash = getchar()) != '\n' && trash != EOF) {}
		printf("\nRepeat: ");
	}
}

void CheckGrade(int* grade) {
	int trash;
	while (true) {
		if (scanf("%d", grade) == 1) {       // число считано
			if (*grade >= 0 && *grade <= 5) {
				while ((trash = getchar()) != '\n' && trash != EOF); // очищаем буфер
				break;                       // корректный ввод
			}
			else {
				printf("Error. Grades must be from 0 to 5. Repeat: ");
			}
		}
		else {
			printf("Error. Enter a number! Repeat: ");
			while ((trash = getchar()) != '\n' && trash != EOF) {}  // очищаем буфер
		}
	}
}

void InputStudentData(Student* s) {
	printf("Enter group number: ");
	CheckInput(&s->group); //s указатель на структуру, то есть адрес объекта.
	getchar(); // съедает \n, и fgets получает нормальный ввод.

	printf("Enter surname of student: ");
	fgets(s->fio.surname, 50, stdin);
	s->fio.surname[strcspn(s->fio.surname, "\n")] = 0;

	printf("Enter name of student: ");
	fgets(s->fio.name, 50, stdin);
	s->fio.name[strcspn(s->fio.name, "\n")] = 0;

	printf("\nEnter grade of math: ");
	CheckGrade(&s->math);

	printf("\nEnter grade of eng: ");
	CheckGrade(&s->eng);

	printf("\nEnter grade of phys: ");
	CheckGrade(&s->phys);

	printf("Social work? Yes/No: ");
	scanf("%3s", s->social);

	while (strcmp(s->social, "Yes") != 0 && strcmp(s->social, "No") != 0) {
		printf("Enter only Yes or No: ");
		scanf("%3s", s->social);
	}
	s->aver = (s->math + s->eng + s->phys) / 3.0;
}

void CreateFile() {
	FILE* f = fopen(FILENAME, "wb");
	if (!f) { printf("Error creating file!\n"); return; }

	int n;
	printf("How many students to add? ");
	CheckInput(&n);

	for (int i = 0; i < n; i++) {
		Student s;
		s.ID = i + 1;
		InputStudentData(&s);

		s.scholarship = 0;
		fwrite(&s, sizeof(Student), 1, f);

	}
	fclose(f);
	printf("File created.\n");
}

void SortByFIO(Student s[], int count) {
	for (int i = 0; i < count - 1; i++) {
		for (int j = 0; j < count - i - 1; j++) {
			if (strcmp(s[j].fio.surname, s[j + 1].fio.surname) > 0) {
				Student temp = s[j];
				s[j] = s[j + 1];
				s[j + 1] = temp;
			}
		}
	}
}

void ViewFile() {
	FILE* f = fopen(FILENAME, "rb");
	if (!f) { printf("File not found!\n"); return; }
	Student s[MAX_STUDENTS];
	int count = 0;

	while (fread(&s[count], sizeof(Student), 1, f) == 1) {
		count++;
	}
	fclose(f);

	//SortByFIO(s, count);

	printf("\nStudent list (sorted):\n");
	for (int i = 0; i < count; i++) {
		printf("ID: %d, Group: %d, Surname: %s, Name: %s, math: %d, eng: %d, phys: %d, Social: %s, avg: %.2lf, scholarship: %.2lf\n",
			s[i].ID, s[i].group, s[i].fio.surname, s[i].fio.name, s[i].math, s[i].eng, s[i].phys,
			s[i].social, s[i].aver, s[i].scholarship);
	}
}

void EditRecord() {
	FILE* f = fopen(FILENAME, "rb+"); // открыть файл в бинарном режиме, разрешив и чтение, и запись
	if (!f) {
		printf("File not found!\n");
		return;
	}

	Student s[MAX_STUDENTS];
	int count = 0;

	while (fread(&s[count], sizeof(Student), 1, f) == 1) count++; // считываем записи в массив

	printf("Enter ID to edit: ");
	int id;
	CheckInput(&id);

	if (id < 1 || id > count) {
		printf("Invalid ID!\n");
		fclose(f);
		return;
	}

	Student* st = &s[id - 1]; // указатель на запись котрую мы будем менять

	printf("\nEditing student %d\n", id);

	InputStudentData(st);// перезаписываем конкретную запись

	rewind(f); // возвращаемся в начало файла
	fwrite(s, sizeof(Student), count, f); //и записываем весь массив

	fclose(f);
	printf("Record updated.\n");
}

void AddNewRecord() {
	FILE* f = fopen(FILENAME, "ab"); //append binary (добавлять новые в конец файла, не стирая старые)
	if (!f) {
		printf("File not found!\n");
		return;
	}

	Student s; //Создаём переменную
	printf("\nEnter new student data:\n");
	InputStudentData(&s);
	s.scholarship = 0;

	FILE* fr = fopen(FILENAME, "rb"); //read binary
	int count = 0; // кол-во считанных студентов
	Student temp; // переменная для считывания
	while (fr && fread(&temp, sizeof(Student), 1, fr) == 1) count++; // проверяем что файл открылся, считываем студентов и кладем в temp
	if (fr) fclose(fr); //закрываем файл
	s.ID = count + 1;

	fwrite(&s, sizeof(Student), 1, f); //записываем нового студента в файл
	fclose(f);

	printf("\nRecord add!\n");
}

void DeleteRecord() {
	FILE* f = fopen(FILENAME, "rb");
	if (!f) {
		printf("File not found!\n");
		return;
	}

	Student s[MAX_STUDENTS]; // массив для хранения данных
	int count = 0; //счетчик, считанных

	while (fread(&s[count], sizeof(Student), 1, f) == 1) count++; // считываем всех студентов по порядку
	fclose(f);

	if (count == 0) {
		printf("File is empty!\n");
		return;
	}

	printf("Enter ID to delete: ");
	int id;
	CheckInput(&id);

	int found = 0; // маркер найденного элемента
	for (int i = 0; i < count; i++) {
		if (s[i].ID == id) {
			found = 1;
			for (int j = i; j < count - 1; j++)
				s[j] = s[j + 1]; //сдвигаем позиции влево от найденного чтобы не было пустоты
			count--; // чтобы неучитывать последний элемент
			break;
		}
	}

	if (!found) {
		printf("ID not found!\n");
		return;
	}

	for (int i = 0; i < count; i++) // перезаписываем ID
		s[i].ID = i + 1;

	f = fopen(FILENAME, "wb"); // открываем чтобы перезаписать файл
	fwrite(s, sizeof(Student), count, f); // записываем из массива
	fclose(f);

	printf("Record deleted.\n");
}

int CorrectFile() {
	int input;
	while (true) {
		printf("\nChoose what you want to do: \n");
		printf("\n1.Edit recording\n");
		printf("2.Add new recording\n");
		printf("3.Delete recording\n");
		printf("0.Exit\n");
		printf("\nChoice: ");
		int input;
		CheckInput(&input);

		switch (input) {
		case 1:
			EditRecord();
			break;
		case 2:
			AddNewRecord();
			break;
		case 3:
			DeleteRecord();
			break;
		case 0:
			return 0;
		default:
			printf("Invalid choice\n");
			break;
		}
		ClearConsole();
	}
	return 0;
}

void CalculateScholarship() {
	FILE* f = fopen(FILENAME, "rb+");
	if (!f) {
		printf("File not found!\n");
		return;
	}

	Student s[MAX_STUDENTS];
	int count = 0;

	while (fread(&s[count], sizeof(Student), 1, f) == 1) {
		count++;
	}

	if (count == 0) {
		printf("File is empty!\n");
		fclose(f);
		return;
	}

	// расчёт
	for (int i = 0; i < count; i++) {
		int minGrade = s[i].math;
		if (s[i].eng < minGrade) minGrade = s[i].eng;
		if (s[i].phys < minGrade) minGrade = s[i].phys;

		int all5 = (s[i].math == 5 && s[i].eng == 5 && s[i].phys == 5);
		int BaseScholarship = (s[i].math == 3 || s[i].eng == 3 || s[i].phys == 3);
		int all2 = (s[i].math <= 2 || s[i].eng <= 2 || s[i].phys <= 2);
		int isSocial = (strcmp(s[i].social, "Yes") == 0);

		// расчёт основной стипендии
		if (all5 && isSocial) s[i].scholarship = BASE_SCHOLARSHIP * 1.5; // общественник-отличник
		else if (all5) s[i].scholarship = BASE_SCHOLARSHIP * 1.25; // отличник
		else if (!all2 && minGrade >= 4) s[i].scholarship = BASE_SCHOLARSHIP * 1.1; // без троек
		else if (!all2 && minGrade == 3 && isSocial) s[i].scholarship = BASE_SCHOLARSHIP * 1.1; // с одной тройкой-общественник
		else if (all2) s[i].scholarship = 0; // неуспевающий
		else s[i].scholarship = BASE_SCHOLARSHIP; // остальные студенты
	}

	// вывод результата
	printf("\nScholarship results:\n\n");
	//SortBySurname(s, count);
	for (int i = 0; i < count; i++) {
		printf("ID: %d | Surname: %s | Name: %s | Avg: %.2f | Social: %s | Scholarship: %.2f\n",
			s[i].ID, s[i].fio.surname, s[i].fio.name, s[i].aver, s[i].social, s[i].scholarship);
	}

	// перезаписываем данные в файл
	rewind(f);
	fwrite(s, sizeof(Student), count, f);

	fclose(f);
}

int main() {
	while (true) {
		printf("\nMenu:\n");
		printf("1 - Create new file\n");
		printf("2 - View file\n");
		printf("3 - Edit records\n");
		printf("4 - Calculate scholarship\n");
		printf("5 - Exit\n");
		printf("Choice: ");
		int input;
		CheckInput(&input);

		switch (input) {
		case 1: CreateFile(); break;
		case 2: ViewFile(); break;
		case 3: CorrectFile(); break;
		case 4: CalculateScholarship(); break;
		case 5: return 0;
		default: printf("Invalid choice\n"); break;
		}
		ClearConsole();
	}
	return 0;
}
