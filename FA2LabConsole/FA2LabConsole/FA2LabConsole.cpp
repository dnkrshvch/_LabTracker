#include <iostream>
#include <string>
#include <locale>
#include <windows.h> 
#include <clocale>
#include <cmath> 
#include <sstream>
#include <iomanip> 

using namespace std;

void Task1();
void Task2();
void Task3();
void Task4();
void Task5();
void Task6();
void Task7();

int main()
{
	SetConsoleOutputCP(CP_UTF8);
	SetConsoleCP(CP_UTF8);

	while (true)
	{
		system("chcp 65001");
		cout << "Меню лабораторных: " << endl;
		cout << "Лабораторная 2" << endl;
		cout << "1. Линейный алгоритм" << endl;
		cout << "2. Линейный алгоритм" << endl;
		cout << "3. Ветвлящийся алгоритм" << endl;
		cout << "4. Ветвлящийся алгоритм" << endl;
		cout << "5. Ветвлящийся алгоритм" << endl;
		cout << "Лабораторная 3" << endl;
		cout << "6. Задание 1" << endl;
		cout << "7. Задание 2" << endl;
		cout << "0. Выход" << endl;

		cout << "Выберите номер задачи: ";

		string input;
		getline(cin, input);

		int choice = -1;
		try
		{
			choice = stoi(input);
		}
		catch (...) {
			choice = -1;
		}
		switch (choice) {
		case 0:
			cout << "" << endl;
			return 0;
		case 1:
			Task1();
			cin.get();
			system("cls");
			break;
		case 2:
			Task2();
			cin.get();
			system("cls");
			break;
		case 3:
			Task3();
			cin.get();
			system("cls");
			break;
		case 4:
			Task4();
			cin.get();
			system("cls");
			break;
		case 5:
			Task5();
			cin.get();
			system("cls");
			break;
		case 6:
			Task6();
			cin.get();
			system("cls");
			break;
		case 7:
			Task7();
			cin.get();
			cin.get();
			system("cls");
			break;
		default:
			cout << "Неверный выбор" << endl;
			break;
		}
	}
}

void Task1() {
	cout << "Задание 1. Линейный алгоритм" << endl;
	double alfa, beta;
	while (true) {
		cout << "Введите α: " << endl;
		string input1;
		getline(cin, input1); // считывает данные из потока до пробела

		cout << "Введите β: " << endl;
		string input2;
		getline(cin, input2);

		stringstream ss1(input1); // Пытаемся распарсить ввод с клавиатуры, через потоки
		stringstream ss2(input2);
		// извлекаем данные из потока и присваиваем переменной
		if (ss1 >> alfa && ss2 >> beta) {
			break;
		}
		else {
			cout << "Ошибка: Введите числовые значения переменных" << endl;
		}
	}

	double z1 = pow(cos(alfa) - cos(beta), 2) - pow(sin(alfa) - sin(beta), 2);
	double z2 = -4 * pow(sin((alfa - beta) / 2), 2) * cos(alfa + beta);

	cout << "Результат Z1 = " << z1 << ", Z2 = " << z2 << endl;
}

void Task2() {
	cout << "Задание 2. Линейный алгоритм" << endl;
	double x = 182.5, y = 18.225, z = -0.03298;
	double psi = fabs(pow(x, y / x) - pow(y / x, 1.0 / 3.0)) + ((y - x) * ((cos(y) - (z / (y - x))) / (1 + pow(y - x, 2))));
	cout << "Результат psi = " << psi << endl;
}

void Task3() {
	cout << "Задание 3. Ветвлящийся алгоритм" << endl;
	double z, b, x;
	while (true) {
		cout << "Введите Z: " << endl;
		string input3;
		getline(cin, input3);
		cout << "Введите B: " << endl;
		string input4;
		getline(cin, input4);

		stringstream ss1(input3);
		stringstream ss2(input4);
		if (ss1 >> z && ss2 >> b) {
			if (z > 0) {
				x = pow(z, 1 / 2);
			}
			else {
				x = pow(z, b) + fabs(b / 2);
			}
			break;
		}
		else {
			cout << "Ошибка: Введите числовые значения переменных" << endl;
		}
	}
	double y = (1 / cos(x)) + log(fabs(tan(x / 2)));
	cout << "При X = " << x << ", B = " << b << " и Z = " << z << " - Y будет равен " << y << endl;
}

void Task4() {
	cout << "Задание 4. Ветвлящийся алгоритм" << endl;
	double x2, y2, w;
	while (true) {
		cout << "Введите значение x: " << endl;
		string input5;
		getline(cin, input5);
		cout << "Введите значение y: " << endl;
		string input6;
		getline(cin, input6);

		stringstream ss1(input5);
		stringstream ss2(input6);

		if (ss1 >> x2 && ss2 >> y2) {
			if (x2 != y2 && x2 != 0 && y2 != 0) {
				double powXandY = x2 * y2;
				double sumXandY = x2 + y2;
				if (powXandY > sumXandY) {
					cout << "Максимальное значение произведение x и y" << endl;
					if (powXandY > 0) {
						w = pow(powXandY, 2);
					}
					else {
						w = pow(0, 2);
					}
				}
				else {
					cout << "Максимальное значение сумма x и y" << endl;
					if (sumXandY > 0) {
						w = pow(sumXandY, 2);
					}
					else {
						w = pow(0, 2);
					}
				}
				cout << "W равна: " << w << endl;
			}
			else {
				cout << "x не должно быть равно y, x и y не м/б =0" << endl;
			}
			break;
		}
		else {
			cout << "Ошибка: Введите числовые значения переменных" << endl;
		}
	}
}

void Task5() {
	cout << "Задание 6. Ветвлящийся алгоритм" << endl;
	double m1 = 0, m2 = 0, t2 = 0;
	while (true) {
		cout << "Введите значение m1: " << endl;
		string input1;
		getline(cin, input1);
		cout << "Введите значение m2: " << endl;
		string input2;
		getline(cin, input2);

		stringstream ss1(input1);
		stringstream ss2(input2);

		if (ss1 >> m1 && ss2 >> m2) {
			double res = fabs(m1 - 2 * m2);
			if (res > 0.1 && res < 1) {
				t2 = (m1 - 2 * m2) / (pow(m1, 2) + pow(2 * m2, 2));
				cout << "по ветке (m1 - 2 * m2) / (pow(m1, 2) + (pow(2 * m2, 2) " << endl;
			}
			else if (res > 1) {
				t2 = 2 * (m1 - m2) * exp(m1 / m2 - 1);
				cout << "по ветке 2 * (m1 - m2) * pow(e, (m1 / m2 - 1)) " << endl;
			}
			cout << "t2 будет равен: " << t2 << endl;
			break;
		}
		else {
			cout << "Ошибка: Введите числовые значения переменных" << endl;
		}
	}
}

void Task6() {
	double a, b, h, x, y, s, delta;
	int n, i;
	while (true) {
		cout << "Введите значение a: " << endl;
		string input1;
		getline(cin, input1);
		cout << "Введите значение b: " << endl;
		string input2;
		getline(cin, input2);
		cout << "Введите значение h: " << endl;
		string input3;
		getline(cin, input3);
		cout << "Введите значение n: " << endl;
		string input4;
		getline(cin, input4);

		cout << "\n    x    |   Y(x)   |   S(x)   ||Y(x)-S(x)|" << endl;
		cout << "----------------------------------------------------" << endl;

		stringstream ss1(input1);
		stringstream ss2(input2);
		stringstream ss3(input3);
		stringstream ss4(input4);

		if (ss1 >> a && ss2 >> b && ss3 >> h && ss4 >> n) {
			a = 0; b = 1; h = 0.1;
			x = a;
			while (x <= b + 1e-9) {
				s = 0;
				for (int k = 1; k <= n; k++) {
					s += pow(-1., k + 1) * pow(x, (2 * k + 1)) / (4 * pow(k, 2) - 1);
				}
				y = ((1 + pow(x, 2)) / 2.0) * atan(x) - x / 2.0;
				delta = fabs(y - s);

				cout << fixed << setprecision(6);
				cout << x << " | " << y << " | " << s << " | " << delta << endl;
				x += h;
			}
			break;
		}
		else {
			cout << "Ошибка: Введите числовые значения переменных" << endl;
		}
	}
}

void Task7() {
	double a = -12, b = 5;
	int n;
	double eps = 10e-4;

	cout << "Введите n: ";
	cin >> n;

	double h = (b - a) / n;

	cout << "--- Метод деления отрезка пополам ---\n";

	// Метод деления пополам
	for (int i = 0; i < n; i++) {
		double x1 = a + i * h;
		double x2 = x1 + h;
		double ya = pow(x1, 3) + 10 * pow(x1, 2) - 50;
		double yb = pow(x2, 3) + 10 * pow(x2, 2) - 50;

		if (ya * yb < 0) {
			double x0, y0;
			int counter = 0;
			do {
				counter++;
				x0 = (x1 + x2) / 2;
				y0 = pow(x0, 3) + 10 * pow(x0, 2) - 50;

				if (fabs(y0) < eps) break;

				if (ya * y0 < 0) x2 = x0;
				else x1 = x0;

			} while (fabs(y0) > eps);

			cout << "x = " << x0 << ", y = " << y0 << ", итерации = " << counter << endl;
		}
	}

	cout << "\n--- Итерационный метод ---\n";

	// Итерационный метод

}