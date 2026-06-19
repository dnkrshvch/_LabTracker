#include <windows.h>
#include <windowsx.h>
#include <commdlg.h>  // GetOpenFileName
#include <tchar.h>
#include "Resource.h"

LRESULT CALLBACK  WndProc(HWND, UINT, WPARAM, LPARAM);

BOOL  Cls_OnCreate(HWND hWnd, LPCREATESTRUCT lpcs);
void  Cls_OnCommand(HWND hWnd, int id, HWND hwndCtl, UINT codeNotify);
void  Cls_OnMenuSelect(HWND hWnd, HMENU hmenu, int item, HMENU hmenuPopup, UINT flags);
void  Cls_OnContextMenu(HWND hWnd, HWND hwndContext, UINT xPos, UINT yPos);
void  Cls_OnPaint(HWND hWnd);
void  Cls_OnDestroy(HWND hWnd);

INT_PTR CALLBACK AboutProc(HWND, UINT, WPARAM, LPARAM);
INT_PTR CALLBACK ControlProc(HWND, UINT, WPARAM, LPARAM);
INT_PTR CALLBACK TextProc(HWND, UINT, WPARAM, LPARAM);

HINSTANCE hInst;

const WCHAR g_szClass[] = L"SP_PR5_Class";
const WCHAR g_szTitle[] = L"SP PR5 — Dialog Boxes";

#define MAX_STRINGS 64
#define MAX_STR_LEN 256
WCHAR g_strings[MAX_STRINGS][MAX_STR_LEN]; // сохранённые строки
int  g_strCount = 0;

#define FILE_BUFFER_SIZE (1024 * 256)    // 256 КБ
WCHAR g_fileBuffer[FILE_BUFFER_SIZE];

int APIENTRY wWinMain(
	_In_   HINSTANCE hInstance,
	_In_opt_ HINSTANCE hPrevInstance,
	_In_   LPTSTR  lpCmdLine,
	_In_   int    nCmdShow)
{
	UNREFERENCED_PARAMETER(hPrevInstance);
	UNREFERENCED_PARAMETER(lpCmdLine);
	hInst = hInstance;

	// Регистрация класса окна 
	WNDCLASSEXW wcex = {};
	wcex.cbSize = sizeof(WNDCLASSEX);
	wcex.style = CS_HREDRAW | CS_VREDRAW;
	wcex.lpfnWndProc = WndProc;
	wcex.hInstance = hInstance;
	wcex.hIcon = LoadIcon(hInstance, MAKEINTRESOURCE(IDI_ICON1));
	wcex.hIconSm = LoadIcon(hInstance, MAKEINTRESOURCE(IDI_SMALL));
	wcex.hCursor = LoadCursor(nullptr, IDC_ARROW);
	wcex.hbrBackground = (HBRUSH)(COLOR_WINDOW + 1);
	wcex.lpszClassName = g_szClass;

	if (!RegisterClassExW(&wcex)) return FALSE;

	// Создание главного окна 
	HMENU hMenu = LoadMenu(hInstance, MAKEINTRESOURCE(IDR_MENU1));
	HWND hWnd = CreateWindowW(
		g_szClass, g_szTitle,
		WS_OVERLAPPEDWINDOW,
		CW_USEDEFAULT, 0, 800, 600,
		nullptr, hMenu, hInstance, nullptr);

	if (!hWnd) return FALSE;

	ShowWindow(hWnd, nCmdShow);
	UpdateWindow(hWnd);

	// Акселераторы 
	HACCEL hAccel = LoadAccelerators(hInstance, MAKEINTRESOURCE(IDR_ACCELERATOR1));

	// Цикл сообщений 
	MSG msg;
	while (GetMessage(&msg, nullptr, 0, 0))
	{
		if (!TranslateAccelerator(hWnd, hAccel, &msg))
		{
			TranslateMessage(&msg);
			DispatchMessage(&msg);
		}
	}
	return (int)msg.wParam;
}

// оконная процедура
LRESULT CALLBACK WndProc(HWND hWnd, UINT message, WPARAM wParam, LPARAM lParam)
{
	switch (message)
	{
		HANDLE_MSG(hWnd, WM_CREATE, Cls_OnCreate);
		HANDLE_MSG(hWnd, WM_COMMAND, Cls_OnCommand);
		HANDLE_MSG(hWnd, WM_MENUSELECT, Cls_OnMenuSelect);
		HANDLE_MSG(hWnd, WM_CONTEXTMENU, Cls_OnContextMenu);
		HANDLE_MSG(hWnd, WM_PAINT, Cls_OnPaint);
		HANDLE_MSG(hWnd, WM_DESTROY, Cls_OnDestroy);
	default:
		return DefWindowProcW(hWnd, message, wParam, lParam);
	}
}

BOOL Cls_OnCreate(HWND hWnd, LPCREATESTRUCT lpcs)
{
	// Инициализируем буфер файла начальным текстом (Шаг 1 диалога 4)
	wcscpy_s(g_fileBuffer, FILE_BUFFER_SIZE, L"Step 1. Ready to work.");
	return TRUE;
}

void Cls_OnCommand(HWND hWnd, int id, HWND hwndCtl, UINT codeNotify)
{
	switch (id)
	{
	case IDM_FILE_EXIT:
		DestroyWindow(hWnd);
		break;


	case IDM_HELP_ABOUT:
		DialogBoxW(hInst, MAKEINTRESOURCE(IDD_ABOUT_DIALOG), hWnd, AboutProc);
		break;

	case IDM_VIEW_TEXT:
		DialogBoxW(hInst, MAKEINTRESOURCE(IDD_TEXT_DIALOG), hWnd, TextProc);
		break;

	case IDM_VIEW_CTL:
	{
		// Сбрасываем счётчик перед открытием диалога
		g_strCount = 0;
		INT_PTR res = DialogBoxW(hInst, MAKEINTRESOURCE(IDD_CONTROL_DIALOG), hWnd, ControlProc);
		if (res == IDOK && g_strCount > 0)
		{
			// Отображаем введённые строки в главном окне через MessageBox
			WCHAR msg[4096] = L"Saved strings:\n";
			for (int i = 0; i < g_strCount; i++)
			{
				wcscat_s(msg, g_strings[i]);
				wcscat_s(msg, L"\n");
			}
			MessageBoxW(hWnd, msg, L"Result", MB_OK | MB_ICONINFORMATION);
			// При необходимости вызовите InvalidateRect(hWnd, nullptr, TRUE)
			// и рисуйте строки в Cls_OnPaint
		}
		break;
	}
	}
}

void Cls_OnMenuSelect(HWND hWnd, HMENU hmenu, int item, HMENU hmenuPopup, UINT flags)
{
	if (flags == 0xFFFF && hmenu == NULL)
		return;

	WCHAR szHint[300] = L"";
	if (!(flags & MF_POPUP) && !(flags & MF_SEPARATOR))
		LoadStringW(hInst, item, szHint, 300);

	HDC hdc = GetDC(hWnd);
	RECT rc;
	GetClientRect(hWnd, &rc);
	HBRUSH hbr = CreateSolidBrush(GetSysColor(COLOR_WINDOW));
	RECT rcHint = { rc.left, rc.bottom - 40, rc.right, rc.bottom };
	FillRect(hdc, &rcHint, hbr);
	DeleteObject(hbr);
	TextOutW(hdc, rc.left + 10, rc.bottom - 30, szHint, lstrlenW(szHint));
	ReleaseDC(hWnd, hdc);
}

void Cls_OnContextMenu(HWND hWnd, HWND hwndContext, UINT xPos, UINT yPos)
{
	HMENU hPopup = CreatePopupMenu();
	if (hPopup)
	{
		AppendMenuW(hPopup, MF_STRING | MF_GRAYED, IDM_EDIT_SELECTALL, L"Select All");
		AppendMenuW(hPopup, MF_STRING | MF_GRAYED, IDM_EDIT_COPY, L"Copy");
		TrackPopupMenu(hPopup, TPM_LEFTALIGN | TPM_RIGHTBUTTON, xPos, yPos, 0, hWnd, nullptr);
		DestroyMenu(hPopup);
	}
}

void Cls_OnPaint(HWND hWnd)
{
	PAINTSTRUCT ps;
	HDC hdc = BeginPaint(hWnd, &ps);
	if (g_strCount > 0)
	{
		int y = 20;
		TextOutW(hdc, 10, y, L"Strings entered in Controls dialog:", 35);
		y += 20;
		for (int i = 0; i < g_strCount; i++)
		{
			TextOutW(hdc, 20, y, g_strings[i], lstrlenW(g_strings[i]));
			y += 18;
		}
	}

	EndPaint(hWnd, &ps);
}

void Cls_OnDestroy(HWND hWnd)
{
	PostQuitMessage(0);
}

INT_PTR CALLBACK AboutProc(HWND hDlg, UINT message, WPARAM wParam, LPARAM lParam)
{
	switch (message)
	{
	case WM_INITDIALOG:
	{
		// Получаем текущее локальное время
		SYSTEMTIME st;
		GetLocalTime(&st);

		WCHAR buf[64];
		wsprintfW(buf, L"%02d.%02d.%04d %02d:%02d:%02d",
			st.wDay, st.wMonth, st.wYear,
			st.wHour, st.wMinute, st.wSecond);

		// Выводим дату/время в элемент IDC_TIME
		SetDlgItemTextW(hDlg, IDC_TIME, buf);
		return TRUE;
	}

	case WM_COMMAND:
		if (LOWORD(wParam) == IDOK)
		{
			EndDialog(hDlg, IDOK);
			return TRUE;
		}
		break;
	}
	return FALSE;
}

INT_PTR CALLBACK ControlProc(HWND hDlg, UINT message, WPARAM wParam, LPARAM lParam)
{
	// Буфер для текущей прочитанной строки (живёт пока открыт диалог)
	static WCHAR currentStr[MAX_STR_LEN];

	switch (message)
	{
	case WM_INITDIALOG:
		currentStr[0] = L'\0';
		return TRUE;

	case WM_COMMAND:
		switch (LOWORD(wParam))
		{
			// Кнопка "Читать" 
		case IDC_LOAD:
			GetDlgItemTextW(hDlg, IDC_EDIT_TEXT, currentStr, MAX_STR_LEN);
			if (currentStr[0] == L'\0')
				MessageBoxW(hDlg, L"Edit field is empty.", L"Warning", MB_OK | MB_ICONWARNING);
			else
				MessageBoxW(hDlg, currentStr, L"Read from editor", MB_OK | MB_ICONINFORMATION);
			break;

			// Кнопка "Добавить" 
		case IDC_ADD:
			if (currentStr[0] == L'\0')
			{
				MessageBoxW(hDlg, L"First click 'Read' to get a string.", L"Warning", MB_OK | MB_ICONWARNING);
			}
			else
			{
				// Добавляем строку в ListBox
				SendDlgItemMessageW(hDlg, IDC_LIST, LB_ADDSTRING, 0, (LPARAM)currentStr);
				// Очищаем поле редактора и буфер
				SetDlgItemTextW(hDlg, IDC_EDIT_TEXT, L"");
				currentStr[0] = L'\0';
			}
			break;

			// Кнопка "Да" — сохранить и закрыть 
		case IDOK:
		{
			// Читаем все строки из ListBox в глобальный массив g_strings
			int count = (int)SendDlgItemMessageW(hDlg, IDC_LIST, LB_GETCOUNT, 0, 0);
			g_strCount = 0;
			for (int i = 0; i < count && g_strCount < MAX_STRINGS; i++)
			{
				SendDlgItemMessageW(hDlg, IDC_LIST, LB_GETTEXT, i,
					(LPARAM)g_strings[g_strCount]);
				g_strCount++;
			}
			EndDialog(hDlg, IDOK);
			break;
		}

		// Кнопка "Отменить" 
		case IDCANCEL:
			EndDialog(hDlg, IDCANCEL);
			break;
		}
		return TRUE;
	}
	return FALSE;
}

INT_PTR CALLBACK TextProc(HWND hDlg, UINT message, WPARAM wParam, LPARAM lParam)
{
	switch (message)
	{
		// Инициализация диалога (Шаг 1) 
	case WM_INITDIALOG:
		// Показываем текущее содержимое g_fileBuffer
		SetDlgItemTextW(hDlg, IDC_EDIT_TEXT, g_fileBuffer);
		// Передаём фокус кнопке "Загрузить"
		SetFocus(GetDlgItem(hDlg, IDC_LOAD));
		return FALSE; // FALSE — мы сами управляем фокусом

	case WM_COMMAND:
		switch (LOWORD(wParam))
		{
			// Кнопка "Load file" (Шаги 2–4) 
		case IDC_LOAD:
		{
			// === ШАГ 4: Стандартный диалог выбора файла ===
			WCHAR szFile[MAX_PATH] = L"";

			OPENFILENAMEW ofn = {};
			ofn.lStructSize = sizeof(ofn);
			ofn.hwndOwner = hDlg;
			ofn.lpstrFilter = L"Text files (*.txt)\0*.txt\0All files (*.*)\0*.*\0";
			ofn.lpstrFile = szFile;
			ofn.nMaxFile = MAX_PATH;
			ofn.lpstrTitle = L"Open text file";
			ofn.Flags = OFN_FILEMUSTEXIST | OFN_PATHMUSTEXIST;

			if (!GetOpenFileNameW(&ofn))
				break; // пользователь нажал Cancel

			// === ШАГ 3: Открываем файл и читаем в g_fileBuffer ===
			HANDLE hFile = CreateFileW(
				szFile,
				GENERIC_READ,
				FILE_SHARE_READ,
				nullptr,
				OPEN_EXISTING,
				FILE_ATTRIBUTE_NORMAL,
				nullptr);

			if (hFile == INVALID_HANDLE_VALUE)
			{
				MessageBoxW(hDlg, L"Cannot open file.", L"Error", MB_OK | MB_ICONERROR);
				break;
			}

			// Читаем как байты — файл может быть ANSI
			char rawBuf[FILE_BUFFER_SIZE / 2] = {};
			DWORD dwRead = 0;
			ReadFile(hFile, rawBuf, sizeof(rawBuf) - 1, &dwRead, nullptr);
			CloseHandle(hFile);

			rawBuf[dwRead] = '\0';

			// Конвертируем ANSI → Unicode
			MultiByteToWideChar(CP_ACP, 0, rawBuf, -1, g_fileBuffer, FILE_BUFFER_SIZE);

			// === ШАГ 2: Отображаем g_fileBuffer в поле редактора ===
			SetDlgItemTextW(hDlg, IDC_EDIT_TEXT, g_fileBuffer);
			break;
		}

		// Кнопка "OK" 
		case IDOK:
			EndDialog(hDlg, IDOK);
			break;

		case IDCANCEL:
			EndDialog(hDlg, IDCANCEL);
			break;
		}
		return TRUE;
	}
	return FALSE;
}
