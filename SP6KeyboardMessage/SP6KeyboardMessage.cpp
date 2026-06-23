#define _CRT_SECURE_NO_WARNINGS
#include <windows.h>
#include <windowsx.h>
#include <string.h>
#include  <stdio.h>
#include <tchar.h>


int     nPosX = 10;
int     nPosY = 30;
LPCTSTR lpszAppName = TEXT("Key and Mouse Demo");
LPCTSTR lpszClassName = TEXT("Key And Mause Demo Class");
HWND    hMainWnd;

BOOL fDraw = 0;
HDC g_hDC;

LRESULT WINAPI WndProc(HWND, UINT, WPARAM, LPARAM);
BOOL Register(HINSTANCE);
HWND Create(HINSTANCE, int);

/*--- WM_DESTROY -----------------------------------------------------*/
void  km_OnDestroy(HWND hwnd);
/*--- WM_CHAR --------------------------------------------------------*/
void  km_OnChar(HWND hwnd, UINT ch, int cRepeat);
/*--- WM_KEYUP,WM_KEYDOWN --------------------------------------------*/
void  km_OnKey(HWND hwnd, UINT vk, BOOL fDown, int cRepeat, UINT flags);
/*--- WM_SYSKEYDOWN, WM_SYSKEYUP  ------------------------------------*/
void  km_OnSysKey(HWND hwnd, UINT vk, BOOL fDown, int cRepeat, UINT flags);
/*--- WM_LBUTTONDOWN, WM_LBUTTONDBLCLK -------------------------------*/
void  km_OnLButtonDown(HWND hwnd, BOOL fDoubleClick, int x, int y, UINT keyFlags);
/*--- WM_LBUTTONUP ---------------------------------------------------*/
void  km_OnLButtonUp(HWND hwnd, int x, int y, UINT keyFlags);
/*--- WM_MOUSEMOVE ---------------------------------------------------*/
void km_OnMouseMove(HWND hwnd, int x, int y, UINT keyFlags, LPARAM lParam);
/*--- WM_PAINT -------------------------------------------------------*/
void  km_OnPaint(HWND hwnd);

int WINAPI _tWinMain(HINSTANCE hInst, HINSTANCE hPrevInst,
	LPTSTR lpszCmdLine, int nCmdShow)
{
	MSG Msg;
	BOOL ok;

	ok = Register(hInst);
	if (!ok) return FALSE;

	hMainWnd = Create(hInst, nCmdShow);
	if (!hMainWnd) return FALSE;
	while (GetMessage(&Msg, NULL, 0, 0))
	{
		TranslateMessage(&Msg);
		DispatchMessage(&Msg);
	}
	return Msg.wParam;
}

BOOL Register(HINSTANCE hinst)
{
	WNDCLASSEX WndClass;
	BOOL fRes;

	memset(&WndClass, 0, sizeof(WNDCLASSEX));
	WndClass.cbSize = sizeof(WNDCLASSEX);
	WndClass.lpszClassName = lpszClassName;
	WndClass.style = CS_HREDRAW | CS_VREDRAW | CS_DBLCLKS;
	WndClass.lpfnWndProc = WndProc;
	WndClass.cbClsExtra = 0;
	WndClass.cbWndExtra = 0;
	WndClass.hInstance = hinst;
	WndClass.hIcon = LoadIcon(NULL, IDI_APPLICATION);
	WndClass.hCursor = LoadCursor(NULL, IDC_ARROW);
	WndClass.hbrBackground = (HBRUSH)(COLOR_WINDOW + 1);
	WndClass.lpszMenuName = NULL;

	fRes = (BOOL)RegisterClassEx(&WndClass);
	return fRes;
}

HWND Create(HINSTANCE hInstance, int nCmdShow)
{
	HWND hwnd = CreateWindowEx(0,
		lpszClassName, lpszAppName,
		WS_OVERLAPPEDWINDOW,
		CW_USEDEFAULT, CW_USEDEFAULT,
		CW_USEDEFAULT, CW_USEDEFAULT,
		NULL, NULL, hInstance, NULL);
	if (hwnd == NULL) return hwnd;
	ShowWindow(hwnd, nCmdShow);
	UpdateWindow(hwnd);

	g_hDC = GetDC(hwnd);

	return hwnd;
}

LRESULT WINAPI
WndProc(HWND hwnd, UINT MesId, WPARAM wParam, LPARAM lParam)
{
	switch (MesId)
	{
		HANDLE_MSG(hwnd, WM_DESTROY, km_OnDestroy);
		HANDLE_MSG(hwnd, WM_CHAR, km_OnChar);
		HANDLE_MSG(hwnd, WM_KEYDOWN, km_OnKey);
		HANDLE_MSG(hwnd, WM_KEYUP, km_OnKey);
	case WM_MOUSEMOVE:
	{
		int x = GET_X_LPARAM(lParam);
		int y = GET_Y_LPARAM(lParam);
		km_OnMouseMove(hwnd, x, y, (UINT)wParam, lParam);
		break;
	}
	HANDLE_MSG(hwnd, WM_LBUTTONDBLCLK, km_OnLButtonDown);
	HANDLE_MSG(hwnd, WM_LBUTTONDOWN, km_OnLButtonDown);
	HANDLE_MSG(hwnd, WM_LBUTTONUP, km_OnLButtonUp);
	HANDLE_MSG(hwnd, WM_PAINT, km_OnPaint);
	HANDLE_MSG(hwnd, WM_SYSKEYUP, km_OnSysKey);
	HANDLE_MSG(hwnd, WM_SYSKEYDOWN, km_OnSysKey);
	default:
		return DefWindowProc(hwnd, MesId, wParam, lParam);
	}
}

void km_OnDestroy(HWND hwnd)
{
	ReleaseDC(hwnd, g_hDC);
	PostQuitMessage(0);
}

void km_OnChar(HWND hwnd, UINT ch, int cRepeat)
{
	TCHAR S[100]; //Буфер для формирования выводимой строки(100 байт)
	HDC DC = GetDC(hwnd);//Получаем контекст устройства отображения

	wsprintf(S, TEXT("WM_CHAR ==> Ch = %c   cRepeat = %d    "), ch, cRepeat);
	SetBkColor(DC, GetSysColor(COLOR_WINDOW)); // Задаем цвет фона
	TextOut(DC, nPosX, nPosY + 20, S, lstrlen(S));//Выводим строку

	ReleaseDC(hwnd, DC);//Освобождаем контекст
}

//=== ���������� ��������� WM_KEYUP,WM_KEYDOWN =======================//
void km_OnKey(HWND hwnd, UINT vk, BOOL fDown, int cRepeat, UINT flags)
{
	TCHAR S[100];
	HDC DC = GetDC(hwnd);

	if (fDown) {
		wsprintf(S, TEXT("WM_KEYDOWN ==> vk = %d fDown = %d cRepeat = %d flags = %d    "),
			vk, fDown, cRepeat, flags);
	}
	else {
		wsprintf(S, TEXT("WM_KEYUP ==> vk = %d fDown = %d cRepeat = %d flags = %d      "),
			vk, fDown, cRepeat, flags);
	}
	SetBkColor(DC, GetSysColor(COLOR_WINDOW));
	TextOut(DC, nPosX, nPosY + 40, S, lstrlen(S));
	ReleaseDC(hwnd, DC);
}


//=== ���������� ��������� WM_LBUTTONDOWN, WM_LBUTTONDBLCLK ==========//
void km_OnLButtonDown(HWND hwnd, BOOL fDoubleClick, int x,
	int y, UINT keyFlags)
{
	TCHAR S[100];
	HDC DC = GetDC(hwnd);

	if (fDoubleClick)
		wsprintf(S, TEXT("WM_LBUTTONDBLCLK ==> Db = %d x = %d y = %d Flags = %d "),
			fDoubleClick, x, y, keyFlags);
	else
	{
		fDraw = TRUE;
		MoveToEx(g_hDC, x, y, NULL);
		SetCapture(hwnd);

		wsprintf(S, TEXT("WM_LBUTTONDOWN ==> Db = %d x = %d y = %d Flags = %d "),
			fDoubleClick, x, y, keyFlags);
	}
	SetBkColor(DC, GetSysColor(COLOR_WINDOW));
	TextOut(DC, nPosX, nPosY + 100, S, lstrlen(S));
	ReleaseDC(hwnd, DC);
}

//=== ���������� ��������� WM_LBUTTONUP ==============================//
void km_OnLButtonUp(HWND hwnd, int x, int y, UINT keyFlags)
{
	TCHAR S[100];
	HDC  DC = GetDC(hwnd);

	wsprintf(S, TEXT("MM LBUTTONUP ==> x = %d y = %d F = %d   "),
		x, y, keyFlags);
	fDraw = FALSE;
	ReleaseCapture();

	SetBkColor(DC, GetSysColor(COLOR_WINDOW));
	TextOut(DC, nPosX, nPosY + 120, S, lstrlen(S));
	ReleaseDC(hwnd, DC);
}

//=== ���������� ��������� WM_MOUSEMOVE ==============================//
void km_OnMouseMove(HWND hwnd, int x, int y, UINT keyFlags, LPARAM lParam)
{
	TCHAR S[100];
	HDC DC = GetDC(hwnd);

	wsprintf(S, TEXT("WM_MOUSEMOVE ==> x = %d y = %d keyFlags = %d    "),
		x, y, keyFlags);

	if ((keyFlags & MK_CONTROL) == MK_CONTROL) SetTextColor(DC, RGB(0, 0, 255));
	if ((keyFlags & MK_LBUTTON) == MK_LBUTTON) SetTextColor(DC, RGB(0, 255, 0));
	if ((keyFlags & MK_RBUTTON) == MK_RBUTTON) SetTextColor(DC, RGB(255, 0, 0));
	if ((keyFlags & MK_SHIFT) == MK_SHIFT)   SetTextColor(DC, RGB(255, 0, 255));

	SetBkColor(DC, GetSysColor(COLOR_WINDOW));
	TextOut(DC, nPosX, nPosY + 80, S, lstrlen(S));

	// Выводим координаты из lParam только в левом верхнем углу
	if (x < 200 && y < 200)
	{
		int lx = GET_X_LPARAM(lParam); // берём из настоящего lParam
		int ly = GET_Y_LPARAM(lParam);

		TCHAR sCoord[100];
		wsprintf(sCoord,
			TEXT("lParam coords: X = %d  Y = %d        "),
			lx, ly);

		SetTextColor(DC, RGB(0, 0, 0));
		SetBkColor(DC, GetSysColor(COLOR_WINDOW));
		TextOut(DC, 5, 5, sCoord, lstrlen(sCoord));
	}

	// След при зажатой левой кнопке
	if (fDraw)
		LineTo(g_hDC, x, y);

	ReleaseDC(hwnd, DC);
}



//=== ���������� ��������� WM_SYSKEYDOWN � WM_SYSKEYUP ===============//
void km_OnSysKey(HWND hwnd, UINT vk, BOOL fDown, int cRepeat, UINT flags)
{
	TCHAR S[100];
	HDC DC = GetDC(hwnd);
	SetBkColor(DC, GetSysColor(COLOR_WINDOW));

	if (fDown)
	{
		wsprintf(S, TEXT("WM_SYSKEYDOWN ==> vk = %d fDown = %d cRepeat = %d flags = %d     "),
			vk, fDown, cRepeat, flags);
		TextOut(DC, nPosX, nPosY + 60, S, lstrlen(S));
		FORWARD_WM_SYSKEYDOWN(hwnd, vk, cRepeat, flags, DefWindowProc);
	}
	else
	{
		wsprintf(S, TEXT("WM_SYSKEYUP == > vk = %d fDown = %d cRepeat = %d flags = %d      "),
			vk, fDown, cRepeat, flags);
		TextOut(DC, nPosX, nPosY + 60, S, lstrlen(S));
		FORWARD_WM_SYSKEYUP(hwnd, vk, cRepeat, flags, DefWindowProc);
	}
	ReleaseDC(hwnd, DC);
}

//=== ���������� ��������� WM_PAINT ==================================//
void km_OnPaint(HWND hwnd)
{
	PAINTSTRUCT PaintStruct;
	RECT Rect;
	static const TCHAR* lpszTitle1 = TEXT("Key and Mouse Demo");
	static const TCHAR* lpszTitle2 = TEXT("Keyboard and Mouse interaction");

	static const TCHAR* SList[] =
	{
	TEXT("WM_CHAR     "),
	TEXT("WM_KEY      "),
	TEXT("WM_SYSKEY   "),
	TEXT("WM_MOUSEMOVE"),
	TEXT("WM_         "),
	TEXT("WM_         ")
	};
	TCHAR S[100], S1[100];
	lstrcpy(S1, TEXT("                                                  "
		"                                     "));
	S1[87] = '\0';

	HDC PaintDC = BeginPaint(hwnd, &PaintStruct);
	SetBkColor(PaintDC, GetSysColor(COLOR_WINDOW));
	GetClientRect(hwnd, &Rect);
	DrawText(PaintDC, lpszTitle1, -1, &Rect, DT_CENTER);

	Rect.top = 20;
	Rect.bottom = 40;
	DrawText(PaintDC, lpszTitle2, -1, &Rect, DT_CENTER);

	for (int i = 0; i < 6; i++)
	{
		lstrcpy(S, SList[i]);
		lstrcat(S, S1);
		TextOut(PaintDC, nPosX, nPosY + (20 * (i + 1)), S, lstrlen(S));
	}
	EndPaint(hwnd, &PaintStruct);
}
