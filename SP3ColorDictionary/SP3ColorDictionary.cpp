#include "framework.h"
#include <tchar.h> // Поддержка Unicode и макроса _T()

// CALLBACK — соглашение о вызове WinAPI.
// HWND — дескриптор окна.
// UINT — тип сообщения.
// WPARAM и LPARAM — дополнительные параметры сообщения.

LRESULT CALLBACK    Pr3_WndProc(HWND, UINT, WPARAM, LPARAM);

LPCTSTR g_lpszClassName = _T("sp_pr2_class");

LPCTSTR g_lpszApplicationTitle = _T("Main app window");
LPCTSTR g_lpszAppText = _T("A list element of 7 colors:");

HWND g_hButton = NULL;
HWND g_hListBox = NULL;

TCHAR g_selectedColorName[50] = _T("");

COLORREF g_selectedColor = RGB(0, 0, 0);

int APIENTRY wWinMain(HINSTANCE hInstance, HINSTANCE hPrevInstance,
	LPTSTR lpszCmdLine, int nCmdShow)
{
	WNDCLASSEX wcex = { 0 }; // Структура с описанием класса окна.

	wcex.cbSize = sizeof(WNDCLASSEX);
	wcex.lpfnWndProc = Pr3_WndProc; // функция, которая будет обрабатывать сообщения окна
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
		550,                      // Ширина окна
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
LRESULT CALLBACK Pr3_WndProc(
	HWND hWnd,
	UINT message,
	WPARAM wParam,
	LPARAM lParam)
{
	switch (message)
	{
	case WM_CREATE:
	{
		HINSTANCE hInst = ((LPCREATESTRUCT)lParam)->hInstance;

		g_hButton = CreateWindow(
			_T("BUTTON"), _T("Exit"),
			WS_CHILD | WS_VISIBLE | BS_PUSHBUTTON | BS_CENTER | BS_VCENTER,
			400, 320, 100, 35,
			hWnd, (HMENU)1,   // ID кнопки
			((LPCREATESTRUCT)lParam)->hInstance, NULL
		);

		g_hListBox = CreateWindow(_T("LISTBOX"), NULL, WS_CHILD | WS_VISIBLE | LBS_STANDARD,
			20, 70, 180, 150,
			hWnd, (HMENU)2,
			hInst, NULL);

		SendMessage(g_hListBox, LB_ADDSTRING, 0, (LPARAM)_T("Black"));
		SendMessage(g_hListBox, LB_ADDSTRING, 0, (LPARAM)_T("Dark Blue"));
		SendMessage(g_hListBox, LB_ADDSTRING, 0, (LPARAM)_T("Green"));
		SendMessage(g_hListBox, LB_ADDSTRING, 0, (LPARAM)_T("Purple"));
		SendMessage(g_hListBox, LB_ADDSTRING, 0, (LPARAM)_T("Red"));
		SendMessage(g_hListBox, LB_ADDSTRING, 0, (LPARAM)_T("Turquoise"));
		SendMessage(g_hListBox, LB_ADDSTRING, 0, (LPARAM)_T("Yellow"));

		break;
	}
	case WM_COMMAND:
	{
		switch (LOWORD(wParam))
		{
		case 1: // кнопка
		{
			DestroyWindow(hWnd);
			return 0;
		}

		case 2:
		{
			if (HIWORD(wParam) == LBN_SELCHANGE)
			{
				int index = SendMessage(g_hListBox, LB_GETCURSEL, 0, 0);
				SendMessage(g_hListBox, LB_GETTEXT, index, (LPARAM)g_selectedColorName);

				switch (index)
				{
				case 0:
					g_selectedColor = RGB(0, 0, 0); // black
					break;

				case 1:
					g_selectedColor = RGB(0, 0, 255); // dark blue
					break;
				case 2:
					g_selectedColor = RGB(50, 220, 60); // green
					break;
				case 3:
					g_selectedColor = RGB(180, 0, 255); // purple
					break;
				case 4:
					g_selectedColor = RGB(255, 0, 0); // Red
					break;
				case 5:
					g_selectedColor = RGB(20, 220, 230); // Turquoise
					break;
				case 6:
					g_selectedColor = RGB(255, 255, 0); // Yellow
					break;
				}
				InvalidateRect(hWnd, NULL, TRUE);
			}
			return 0;
		}
		}
		break;
	}

	case WM_PAINT:
	{
		PAINTSTRUCT ps;
		HDC hdc = BeginPaint(hWnd, &ps);
		TextOut(hdc, 10, 10, g_lpszAppText, lstrlen(g_lpszAppText));
		SetTextColor(hdc, g_selectedColor);
		SetBkMode(hdc, TRANSPARENT);
		TextOut(hdc, 250, 120, g_selectedColorName, lstrlen(g_selectedColorName));
		EndPaint(hWnd, &ps);
		return 0;
	}
	case WM_DESTROY:
	{
		PostQuitMessage(5); // 5 — код завершения
		return 0;
	}
	}
	return DefWindowProc(hWnd, message, wParam, lParam); // Стандартная обработка всех остальных сообщений.
}

