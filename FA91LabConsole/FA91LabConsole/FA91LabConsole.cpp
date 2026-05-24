#define _CRT_SECURE_NO_WARNINGS
#include <stdio.h>
#include <stdlib.h>
#include <time.h>
#include <conio.h>

struct listElement {
	int value;
	struct listElement* next;
};

void ClearConsole() {
	printf("\nPress any key to continue...\n");
	_getch();
	system("cls");
}

void CheckInput(int* input) {
	while (true) {
		if (scanf("%d", input) != 1 || *input < 0) {
			printf("Invalid input! Enter a number >= 0. \nRepeat: ");
			int trash;
			while ((trash = getchar()) != '\n' && trash != EOF) {}
		}
		else break;
	}
}

listElement* FIRST = NULL; // глобальная переменная для адресса первого элемента списка

listElement* CreateLIFO(int N) {
	listElement* TMP = NULL; // для хранения адреса предыдущего первого элемента списка

	for (int i = 0; i < N; i++) {
		TMP = FIRST; // текущий первый элемент
		FIRST = new listElement; // новый элемент
		FIRST->next = TMP; // указатель на предыдущий первый элемент
		FIRST->value = rand() % 1000; //случ. знач.
		printf("%d - %d\n", i + 1, FIRST->value);
	}
	return FIRST; // указатель на первый элемент
}

void ViewList(listElement* list) {
	if (!list) {
		printf("List is empty.\n");
		return;
	}

	int i = 1;
	while (list) {
		printf("%2d ADDR: %p VALUE: %d  NEXT: %p\n",
			i, (void*)list, list->value, (void*)list->next);
		list = list->next; // переход к следующему
		i++;
	}
}

void AddElement() {
	int count;
	printf("How many elements to add? ");
	CheckInput(&count);

	for (int i = 0; i < count; i++) {
		listElement* tmp = new listElement;
		tmp->value = rand() % 1000;
		tmp->next = FIRST; //новый указывает на текущий
		FIRST = tmp; // новый - первым
		printf("Added: %d\n", tmp->value);
	}
}

void DeleteElementsBetween() {
	if (!FIRST || !FIRST->next) {
		printf("List is too short.\n");
		return;
	}

	struct listElement* p = FIRST; // временный указатель
	struct listElement* minElement = FIRST; // минимальный элемент
	struct listElement* maxElement = FIRST; // максимальный элемент

	while (p) {
		if (p->value < minElement->value) minElement = p; // проходим по всем элементам - если находим меньше р - записываем в минЭл
		if (p->value > maxElement->value) maxElement = p;
		p = p->next;// переходим к следующему элементу
	}

	struct listElement* start = NULL; // откуда начинаем удалять
	struct listElement* end = NULL; // до какого элемента
	p = FIRST;

	while (p) { // делаем цикл - чтобы понять какой элемент будет началом - минимальный или максимальный
		if (p == minElement) { start = minElement; end = maxElement; break; }
		if (p == maxElement) { start = maxElement; end = minElement; break; }
		p = p->next;
	}

	if (start->next == end) {
		printf("No elements between min and max.\n");
		return;
	}

	struct listElement* curr = start->next; // элемент с которого удаляем
	struct listElement* prev = start; // предыдущий элемент перед curr
	int count = 0;

	while (curr != end) {
		struct listElement* del = curr;
		curr = curr->next;
		free(del);
		count++;
	}

	start->next = end; // соединяем элементы

	printf("%d elements between min and max deleted.\n", count);
}

void DeleteList(listElement* list) {
	listElement* tmp;
	while (list) {
		tmp = list; // текущий элемент для удаления
		list = list->next; // сдвигаем основной указатель
		delete tmp; // удаляем
	}
}

//////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////

struct listElement2 {
	int value;
	struct listElement2* next;
	struct listElement2* prev;
};

listElement2* first = NULL;
listElement2* last = NULL;

listElement2* CreateFifo(int N) {
	for (int i = 0; i < N; i++) {
		listElement2* temp = new listElement2;
		temp->value = rand() % 1000;
		temp->next = NULL;
		temp->prev = last;   // previous = old last

		if (last) {
			last->next = temp;  // старый последний указывает на новый
		}
		else {
			first = temp;       // если список пуст — новый узел становится первым
		}

		last = temp;            // новый элемент теперь последний

		printf("%d - %d\n", i + 1, temp->value);
	}

	return first;
}

void PrintList(listElement2* temp) {
	if (!temp) {
		printf("List is empty.\n");
		return;
	}

	int i = 1;
	while (temp) {
		printf("%2d ADDR: %p VALUE: %d  NEXT: %p  PREV: %p\n",
			i, (void*)temp, temp->value, (void*)temp->next, (void*)temp->prev);
		temp = temp->next; // переход к следующему
		i++;
	}
}

void AddElementIn2SList() {
	int count;
	printf("How many elements to add? ");
	CheckInput(&count);

	for (int i = 0; i < count; i++) {
		listElement2* temp = new listElement2;
		temp->value = rand() % 1000;
		temp->next = NULL;
		temp->prev = last;

		if (last != NULL) {
			last->next = temp;
		}
		else {
			first = temp;
		}
		last = temp;
		printf("Added: %d\n", temp->value);
	}
}

void DeleteAfterMax() {
	if (!first || !first->next) {
		printf("List is too short.\n");
		return;
	}

	struct listElement2* p = first;
	struct listElement2* maxElement = first; 

	while (p) {
		if (p->value > maxElement->value) maxElement = p;
		p = p->next;
	}

	struct listElement2* start = NULL; // откуда начинаем удалять
	p = first;

	while (p) { // делаем цикл - чтобы понять какой элемент будет началом
		if (p == maxElement) { start = maxElement; break; }
		p = p->next;
	}

	if (start->next == NULL) {
		printf("No elements after max element.\n");
		return;
	}

	struct listElement2* curr = start->next; // элемент с которого удаляем
	struct listElement2* prev = start; // предыдущий элемент перед curr
	int count = 0;

	while (curr != NULL) {
		struct listElement2* del = curr;
		curr = curr->next;
		free(del);
		count++;
	}
	maxElement->next = NULL; // обнуляем связи
	last = maxElement;
	printf("%d elements between min and max deleted.\n", count);
}

void DeleteList2(listElement2* list) {
	listElement2* temp;
	while (list) {
		temp = list; // текущий элемент для удаления
		list = list->next; // сдвигаем основной указатель
		delete temp; // удаляем
	}
	list = NULL;
	first = NULL;
	last = NULL;
}

//////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////

int main() {
	srand(time(0));

	while (true) {
		printf("menu:\n");
		printf("Task 1. Delete element between minimal and maximal element\n");
		printf("1. Create list\n");
		printf("2. View list\n");
		printf("3. Add elements\n");
		printf("4. Delete elements between min and max\n");
		printf("\nTask 2. Delete element after maximal element\n");
		printf("5. Create list\n");
		printf("6. View list\n");
		printf("7. Add elements\n");
		printf("8. Delete elements after max\n");
		printf("0. Exit\n");
		printf("Choose number: ");

		int input;
		CheckInput(&input);

		switch (input) {
		case 1: {
			int N;
			printf(
				"Enter size: ");
			CheckInput(&N);
			FIRST = CreateLIFO(N);
			break;
		}
		case 2: ViewList(FIRST); break;
		case 3: AddElement(); break;
		case 4: DeleteElementsBetween(); break;
		case 5:
			int size;
			printf("Enter size: ");
			CheckInput(&size);
			first = CreateFifo(size);
		case 6: PrintList(first); break;
		case 7: AddElementIn2SList(); break;
		case 8: DeleteAfterMax(); break;
		case 0: DeleteList(FIRST); DeleteList2(first); return 0;

		default: printf("Invalid choice\n");
		}

		ClearConsole();
	}
}