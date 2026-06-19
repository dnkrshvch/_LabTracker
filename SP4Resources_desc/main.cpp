#include <windows.h>
#include <windowsx.h>
#include "Resource.h"
#include <tchar.h> // Поддержка Unicode и макроса _T()

LRESULT CALLBACK    WndProc(HWND, UINT, WPARAM, LPARAM);
HINSTANCE hInst;
const WCHAR g_lpszClassName[] = L"sp_pr3_class";
const WCHAR g_lpszApplicationTitle[] = L"Main app window";
const WCHAR g_lpszClearSpace[] = L"" ;     

BOOL Cls_OnCreate(HWND hWnd, LPCREATESTRUCT lpCreateStruct);
void Cls_OnCommand(HWND hWnd, int id, HWND hwndCtl, UINT codeNotify);
void Cls_OnMenuSelect(HWND hWnd, HMENU hmenu, int item, HMENU hmenuPopup, UINT flags);
void Cls_OnContextMenu(HWND hWnd, HWND hwndContext, UINT xPos, UINT yPos);
void Cls_OnPaint(HWND hWnd);
void Cls_OnLButtonDown(HWND hWnd, BOOL fDoubleClick, int x, int y, UINT keyFlags);
void Cls_OnDestroy(HWND hWnd);

int APIENTRY wWinMain(_In_ HINSTANCE hInstance, _In_opt_ HINSTANCE hPrevInstance, _In_ LPTSTR lpCmdLine, _In_ int nCmdShow)
{
	UNREFERENCED_PARAMETER(hPrevInstance);
	UNREFERENCED_PARAMETER(lpCmdLine);
	hInst = hInstance;
	WNDCLASSEXW wcex = {}; // Структура с описанием класса окна.

	wcex.cbSize = sizeof(WNDCLASSEX);
	wcex.style = CS_HREDRAW | CS_VREDRAW;
	wcex.lpfnWndProc = WndProc; // функция, которая будет обрабатывать сообщения окна
	wcex.lpszClassName = g_lpszClassName;  // имя класса окна.
	wcex.cbClsExtra = 0;
	wcex.cbWndExtra = 0;
	wcex.hInstance = hInstance;
	wcex.hIcon = LoadIcon(hInstance, MAKEINTRESOURCE(IDI_ICON1));
	wcex.hIconSm = LoadIcon(hInstance, MAKEINTRESOURCE(IDI_SMALL));
	wcex.hCursor = LoadCursor(hInstance, MAKEINTRESOURCE(IDC_CURSOR1));

	//wcex.hIcon = (HICON)LoadImage(hInstance, MAKEINTRESOURCE(IDI_ICON1), IMAGE_ICON, 32, 32, LR_DEFAULTCOLOR);

	wcex.hbrBackground = CreateSolidBrush(RGB(255, 192, 203)); // цвет фона
	wcex.lpszMenuName = nullptr;

	if (!RegisterClassExW(&wcex)) return FALSE;// регистрация класса окна (без этого окно не создасться)

	HMENU hMenu = LoadMenu(hInstance, MAKEINTRESOURCE(IDR_MENU1));

	HWND hWnd = CreateWindowW(
		g_lpszClassName, g_lpszApplicationTitle,
		WS_OVERLAPPED | WS_CAPTION | WS_SYSMENU | WS_MINIMIZEBOX,
		CW_USEDEFAULT, 0, 800, 750,
		nullptr, hMenu, hInstance, nullptr
	);

	if (!hWnd) return FALSE;

	ShowWindow(hWnd, nCmdShow);
	UpdateWindow(hWnd);

	HACCEL hAccel = LoadAccelerators(hInstance, MAKEINTRESOURCE(IDR_ACCELERATOR1));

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
		HANDLE_MSG(hWnd, WM_LBUTTONDOWN, Cls_OnLButtonDown);
		HANDLE_MSG(hWnd, WM_DESTROY, Cls_OnDestroy);

	default:
		return DefWindowProcW(hWnd, message, wParam, lParam);
	}
}
BOOL Cls_OnCreate(HWND hWnd, LPCREATESTRUCT lpCreateStruct)
{
	HMENU hMainMenu = GetMenu(hWnd);
	if (hMainMenu)
	{
		HMENU hFileMenu = GetSubMenu(hMainMenu, 0);
		if (hFileMenu)
		{
			InsertMenuW(hFileMenu, 3, MF_BYPOSITION | MF_SEPARATOR, 0, nullptr);
			InsertMenuW(hFileMenu, 3, MF_BYPOSITION | MF_STRING, IDM_FILE_EXIT, L"Exit");
		}
	}
	return TRUE;
}
void Cls_OnCommand(HWND hWnd, int id, HWND hwndCtl, UINT codeNotify)
{
	switch (id)
	{
	case IDM_FILE_NEW:
	{
		MessageBoxW(hWnd, L"Item selected 'Create'", L"Menu File", MB_OK);
		HMENU hMenu = GetMenu(hWnd);
		EnableMenuItem(hMenu, IDM_EDIT_SELECTALL, MF_BYCOMMAND | MF_ENABLED);
	}
	break;
	case IDM_FILE_OPEN:
		MessageBoxW(hWnd, L"Item selected 'Open'", L"Menu File ", MB_OK);
		break;
	case IDM_FILE_CLOSE:
	{
		MessageBoxW(hWnd, L"Item selected 'Close file'", L"Menu File", MB_OK);
		HMENU hMenu = GetMenu(hWnd);
		EnableMenuItem(hMenu, IDM_EDIT_SELECTALL, MF_BYCOMMAND | MF_GRAYED);
		EnableMenuItem(hMenu, IDM_EDIT_CUT, MF_BYCOMMAND | MF_GRAYED);
		EnableMenuItem(hMenu, IDM_EDIT_COPY, MF_BYCOMMAND | MF_GRAYED);
		EnableMenuItem(hMenu, IDM_EDIT_PASTE, MF_BYCOMMAND | MF_GRAYED);
	}
	break;
	case IDM_FILE_EXIT:
		DestroyWindow(hWnd);
		break;
	case IDM_EDIT_SELECTALL:
	{
		MessageBoxW(hWnd, L"Item selected 'Select all'", L"Menu Editing", MB_OK);
		HMENU hMenu = GetMenu(hWnd);
		EnableMenuItem(hMenu, IDM_EDIT_COPY, MF_BYCOMMAND | MF_ENABLED);
	}
	break;
	case IDM_EDIT_CUT:
		MessageBoxW(hWnd, L"Item selected 'Cut'", L"Menu Editing", MB_OK);
		break;
	case IDM_EDIT_COPY:
		MessageBoxW(hWnd, L"Item selected 'Copy'", L"Menu Editing", MB_OK);
		break;
	case IDM_EDIT_PASTE:
		MessageBoxW(hWnd, L"Item selected 'Paste'", L"Menu Editing", MB_OK);
		break;
	case IDM_HELP_CONTENTS:
		MessageBoxW(hWnd, L"Item selected 'Help'", L"Menu Help", MB_OK);
		break;
	case IDM_HELP_ABOUT:
		MessageBoxW(hWnd, L"Item selected 'About app'", L"Menu Help", MB_OK);
		break;
	default:
	{
		WCHAR errorBuf[256];
		wsprintfW(errorBuf, L"Command with ID %d is not implemented", id);
		MessageBoxW(hWnd, errorBuf, L"Error", MB_OK | MB_ICONWARNING);
	}
	break;
	}
}

void Cls_OnMenuSelect(HWND hWnd, HMENU hmenu, int item, HMENU hmenuPopup, UINT flags)
{
	if (flags == 0xFFFF && hmenu == NULL)
		return;

	WCHAR szHint[300] = L"";
	if (!(flags & MF_POPUP) && !(flags & MF_SEPARATOR))
	{
		LoadStringW(hInst, item, szHint, 300);
	}
	HDC hdc = GetDC(hWnd);
	RECT rc;
	GetClientRect(hWnd, &rc);
	TextOutW(hdc, rc.left + 10, rc.bottom - 30, g_lpszClearSpace, lstrlenW(g_lpszClearSpace));
	TextOutW(hdc, rc.left + 10, rc.bottom - 30, szHint, lstrlenW(szHint));
	ReleaseDC(hWnd, hdc);
}

void Cls_OnContextMenu(HWND hWnd, HWND hwndContext, UINT xPos, UINT yPos)
{
	HMENU hPopup = CreatePopupMenu();
	if (hPopup)
	{
		HMENU hMainMenu = GetMenu(hWnd);
		UINT stateSelect = GetMenuState(hMainMenu, IDM_EDIT_SELECTALL, MF_BYCOMMAND);
		UINT stateCopy = GetMenuState(hMainMenu, IDM_EDIT_COPY, MF_BYCOMMAND);
		if (stateSelect == (UINT)-1) stateSelect = MF_GRAYED;
		if (stateCopy == (UINT)-1) stateCopy = MF_GRAYED;
		AppendMenuW(hPopup, MF_STRING | (stateSelect & (MF_GRAYED | MF_DISABLED | MF_ENABLED)), IDM_EDIT_SELECTALL, L"Select All");
		AppendMenuW(hPopup, MF_STRING | (stateCopy & (MF_GRAYED | MF_DISABLED | MF_ENABLED)), IDM_EDIT_COPY, L"Copy");

		TrackPopupMenu(hPopup, TPM_LEFTALIGN | TPM_RIGHTBUTTON, xPos, yPos, 0, hWnd, nullptr);
		DestroyMenu(hPopup);
	}
}

void Cls_OnPaint(HWND hWnd)
{
	PAINTSTRUCT ps;
	HDC hdc = BeginPaint(hWnd, &ps);
	EndPaint(hWnd, &ps);
}

void Cls_OnLButtonDown(HWND hWnd, BOOL fDoubleClick, int x, int y, UINT keyFlags)
{
	WCHAR buffer[100];

	wsprintfW(
		buffer,
		L"Mouse click: X = %d, Y = %d",
		x,
		y
	);

	MessageBoxW(
		hWnd,
		buffer,
		L"WM_LBUTTONDOWN",
		MB_OK
	);
}

void Cls_OnDestroy(HWND hWnd)
{
	PostQuitMessage(0);
}
