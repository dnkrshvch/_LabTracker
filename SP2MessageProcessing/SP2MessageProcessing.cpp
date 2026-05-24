#include "framework.h"
#include <tchar.h> // Поддержка Unicode и макроса _T()

// CALLBACK — соглашение о вызове WinAPI.
// HWND — дескриптор окна.
// UINT — тип сообщения.
// WPARAM и LPARAM — дополнительные параметры сообщения.
LRESULT CALLBACK    Pr2_WndProc(HWND, UINT, WPARAM, LPARAM);

LPCTSTR g_lpszClassName = _T("sp_pr2_class");

LPCTSTR g_lpszApplicationTitle = _T("Главное окно приложения");

LPCTSTR g_lpszDestroyMessage = _T("Поступило сообщение WM_DESTROY, из обработчика которого и выполнен данный вывод. Сообщение поступило в связи с разрушением окна приложения");
LPCTSTR g_lpszCreateMessage = _T("Выполняется обработка WM_CREATE");

LPCTSTR g_lpszClickMessage =
_T("Handling the WM_LBUTTONDOWN message, which is sent to a window when the left mouse button is clicked");

#define MAX_POINTS 1000

int g_pointsX[MAX_POINTS];
int g_pointsY[MAX_POINTS];
int g_count = 0;

HWND g_hButton = NULL;
HWND g_hEdit = NULL;

int APIENTRY wWinMain(HINSTANCE hInstance, HINSTANCE hPrevInstance,
	LPTSTR lpszCmdLine, int nCmdShow)
{
	WNDCLASSEX wcex = { 0 }; // Структура с описанием класса окна.

	wcex.cbSize = sizeof(WNDCLASSEX);
	wcex.lpfnWndProc = Pr2_WndProc; // функция, которая будет обрабатывать сообщения окна
	wcex.hInstance = hInstance;
	wcex.lpszClassName = g_lpszClassName;  // имя класса окна.

	wcex.hbrBackground = CreateSolidBrush(RGB(255, 192, 203)); // цвет фона

	RegisterClassEx(&wcex); // регистрация класса окна (без этого окно не создасться)

	// Создание главного окна приложения.
	HWND hWnd = CreateWindow(
		g_lpszClassName,          // Имя класса окна
		g_lpszApplicationTitle,   // Заголовок окна
		WS_OVERLAPPEDWINDOW,      // Стиль обычного окна Windows
		CW_USEDEFAULT,            // Позиция X по умолчанию
		CW_USEDEFAULT,            // Позиция Y по умолчанию
		600,                      // Ширина окна
		400,                      // Высота окна
		nullptr,                  // Родительское окно отсутствует
		nullptr,                  // Меню отсутствует
		hInstance,                // Дескриптор приложения
		nullptr);                 // Дополнительные параметры отсутствуют

	ShowWindow(hWnd, nCmdShow); 	// Показ окна на экране.

	MSG msg; // структура для хранения сообщений

	while (GetMessage(&msg, nullptr, 0, 0))
	{
		TranslateMessage(&msg); // Преобразование сообщений клавиатуры.
		DispatchMessage(&msg); // Передача сообщения оконной процедуре.
	}

	return (int)msg.wParam; // Возврат кода завершения приложения.
}

// оконная процедура
LRESULT CALLBACK Pr2_WndProc(
	HWND hWnd,
	UINT message,
	WPARAM wParam,
	LPARAM lParam)
{
	switch (message)
	{
	case WM_CREATE:
	{
		MessageBox(hWnd, g_lpszCreateMessage, _T("WM_CREATE"), MB_OK);

		g_hButton = CreateWindow(
			_T("BUTTON"),
			_T("Нажми меня"),
			WS_CHILD | WS_VISIBLE | BS_PUSHBUTTON,
			20, 20, 220, 30,
			hWnd,
			(HMENU)1,   // ID кнопки
			((LPCREATESTRUCT)lParam)->hInstance,
			NULL
		);

		// Поле ввода
		g_hEdit = CreateWindow(
			_T("EDIT"),
			_T(""),
			WS_CHILD | WS_VISIBLE | WS_BORDER | ES_LEFT,
			20, 70, 200, 25,
			hWnd,
			(HMENU)2,   // ID edit
			((LPCREATESTRUCT)lParam)->hInstance,
			NULL
		);
		return 0;
	}

	case WM_COMMAND:
	{
		switch (LOWORD(wParam))
		{
		case 1: // кнопка
			MessageBox(hWnd,
				_T("Нажата кнопка"), _T("WM_COMMAND"), MB_OK);
			break;

		case 2: // edit
			if (HIWORD(wParam) == EN_CHANGE)
			{
				MessageBox(hWnd, _T("Работа с Edit"), _T("WM_COMMAND"), MB_OK);
			}
			break;
		}
		return 0;
	}

	case WM_LBUTTONDOWN:
	{
		// координаты мыши
		if (g_count < MAX_POINTS)
		{
			g_pointsX[g_count] = LOWORD(lParam);
			g_pointsY[g_count] = HIWORD(lParam);
			g_count++;
		}

		// окно перерисовавается
		InvalidateRect(hWnd, NULL, TRUE);
		return 0;
	}

	case WM_PAINT:
	{
		PAINTSTRUCT ps;
		HDC hdc = BeginPaint(hWnd, &ps);

		for (int i = 0; i < g_count; i++)
		{
			TextOut(
				hdc,
				g_pointsX[i],
				g_pointsY[i],
				g_lpszClickMessage,
				lstrlen(g_lpszClickMessage)
			);
		}

		EndPaint(hWnd, &ps);
		return 0;
	}

	case WM_DESTROY:

		MessageBox(hWnd, g_lpszDestroyMessage, _T("WM_DESTROY"), MB_OK);

		PostQuitMessage(5); // 5 — код завершения

		return 0;
	}

	return DefWindowProc(hWnd, message, wParam, lParam); // Стандартная обработка всех остальных сообщений.
}


