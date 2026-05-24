#define _CRT_SECURE_NO_WARNINGS
#include <stdio.h>
#include <conio.h> 
#include <math.h>
#include <process.h>
#include <locale.h>

void ClearConsole() {
	printf("\nPress any key to continue...\n");
	_getch();
	system("cls");
}

void Task1() {

	double a, b, h, x, s, y, delta;
	int n, k;

	system("cls");  fflush(stdin);
	//printf("Enter a:");
	//scanf_s("%lf", &a);
	//printf("Enter b:");
	//scanf_s("%lf", &b);
	//printf("Enter h:");
	//scanf_s("%lf", &h);
	printf("Enter n:");
	while (scanf("%d", &n) != 1 || n <= 0) {
		printf("Enter positive number. Repeat: ");
		int clean;
		while ((clean = getchar()) != '\n' && clean != EOF) {}
	}
	//scanf_s("%d", &n);

	printf("\n");
	puts("   x  |   Y(x)  |  S(x)  |    Y(x)-S(x)  |");
	puts("----------------------------------------- ");
	a = 0, b = 1, h = 0.1;
	x = a;
	while (x <= b + 1e-9) {
		s = 0.0;

		for (k = 1; k <= n; k++) {
			s += pow(-1, k + 1) * pow(x, 2 * k + 1) / (4.0 * k * k - 1);
		}

		y = ((1 + x * x) / 2.0) * atan(x) - x / 2.0;

		delta = fabs(y - s);

		printf(" %.2lf   |  %.7lf  |  %.7lf  |  %.7lf\n", x, y, s, delta);

		x += h;
	}
}

void Task2() {
	int n;
	double a, b, y_a, y_b, h, x0, y0;
	double eps = 10e-4;

	printf("Enter n: ");
	while (scanf("%d", &n) != 1 || n <= 0) {
		printf("Enter positive number. Repeat: ");
		int trash;
		while ((trash = getchar()) != '\n' && trash != EOF) {} // очистка мусора
	}

	//scanf("%d", &n);
	//printf("Enter a: ");
	//scanf("%lf", &a);
	//printf("Enter b: ");
	//scanf("%lf", &b);
	a = -12, b = 5;

	h = (b - a) / n;

	while (a < b) {
		y_a = pow(a, 3) + 10 * pow(a, 2) - 50;
		y_b = pow(a + h, 3) + 10 * pow(a + h, 2) - 50;

		if ((y_a * y_b) < 0) {
			double x_1 = a, x_2 = a + h;
			int counter = 0;

			do {
				counter++;
				x0 = (x_1 + x_2) / 2;
				y0 = pow(x0, 3) + 10 * pow(x0, 2) - 50;

				if (fabs(y0) < eps) {
					printf("1.Pri x = %.4lf y = %.4lf. Chislo iteraciy = %d\n", x0, y0, counter);
					break;
				}
				else {
					if ((y_a * y0) < 0) {
						x_2 = x0;
					}
					else {
						x_1 = x0;
					}
				}
			} while (fabs(y0) > eps);

			counter = 0;
			x0 = a;
			do {
				counter++;
				y0 = pow(x0, 3) + 10 * pow(x0, 2) - 50;
				x0 = x0 + pow(10, -5);

			} while (fabs(y0) > eps && x0 <= b);
			printf("2.Pri x = %.4lf y = %.4lf. Chislo iteraciy = %d\n", x0, y0, counter);
		}
		a += h;
	}
}

int main() {
	while (true) {
		printf("1. Task 1\n");
		printf("2. Task 2\n");
		printf("0. Exit\n");
		int input;
		printf("\nEnter number of task: ");
		scanf("%d", &input);

		switch (input) {
		case 1:
			Task1();
			break;
		case 2:
			Task2();
			break;
		case 0:
			return 0;
		default:
			printf("No such option.\n");
			break;
		}
		ClearConsole();
	}
}