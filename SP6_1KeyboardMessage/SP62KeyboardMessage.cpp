#define _CRT_SECURE_NO_WARNINGS
#include <windows.h>
#include <windowsx.h>
#include <tchar.h>

// Параметры варианта 4:
// X0=40, Y0=140, CX=200, CY=100
// K1=S(влево), K2=D(вправо), K3=X(вверх), K4=C(вниз)
// d=15, Маркер=Треугольник, n=5, CF=RGB(255,255,0) (красный+зелёный=жёлтый)

// Параметры окна-рамки
int frameX = 40;
int frameY = 140;
int frameCX = 200;
int frameCY = 100;
const int D = 15;   // шаг перемещения
const int N = 5;    // каждое N-е сообщение мыши
const COLORREF CF = RGB(255, 255, 0); // жёлтый (красный + зелёный)

// Дочернее окно-рамка
HWND hFrameWnd = NULL;

// Режим рисования следа
BOOL fDrawMode = FALSE;
BOOL fDrawing = FALSE; // ЛКМ зажата

// Счётчик сообщений WM_MOUSEMOVE
int mouseMoveCount = 0;

// Имена классов
LPCTSTR lpszMainClass = TEXT("MainWindowClass");
LPCTSTR lpszFrameClass = TEXT("FrameWindowClass");
LPCTSTR lpszAppName = TEXT("Lab6 Task3 - Variant 4");

HINSTANCE g_hInst;

// Прототипы
LRESULT WINAPI MainWndProc(HWND, UINT, WPARAM, LPARAM);
LRESULT WINAPI FrameWndProc(HWND, UINT, WPARAM, LPARAM);
BOOL RegisterClasses(HINSTANCE);
HWND CreateMainWindow(HINSTANCE, int);

// Рисование маркера-треугольника в точке (x,y)
void DrawTriangleMarker(HDC hdc, int x, int y)
{
    const int SIZE = 6;
    POINT pts[3] = {
        { x,        y - SIZE }, // верхняя вершина
        { x - SIZE, y + SIZE }, // нижняя левая
        { x + SIZE, y + SIZE }  // нижняя правая
    };
    HBRUSH hBrush = CreateSolidBrush(CF);
    HPEN   hPen = CreatePen(PS_SOLID, 1, CF);
    HBRUSH hOldBrush = (HBRUSH)SelectObject(hdc, hBrush);
    HPEN   hOldPen = (HPEN)SelectObject(hdc, hPen);

    Polygon(hdc, pts, 3);

    SelectObject(hdc, hOldBrush);
    SelectObject(hdc, hOldPen);
    DeleteObject(hBrush);
    DeleteObject(hPen);
}

// Вывод координат рамки в нижней части главного окна
void DrawFrameCoords(HWND hMainWnd)
{
    RECT rc;
    GetClientRect(hMainWnd, &rc);

    HDC hdc = GetDC(hMainWnd);
    TCHAR S[100];
    wsprintf(S, TEXT("Frame position: X = %d   Y = %d        "), frameX, frameY);

    SetBkColor(hdc, GetSysColor(COLOR_WINDOW));
    SetTextColor(hdc, CF);

    // Выводим в нижней части окна
    TextOut(hdc, 10, rc.bottom - 30, S, lstrlen(S));

    ReleaseDC(hMainWnd, hdc);
}

// WinMain
int WINAPI _tWinMain(HINSTANCE hInst, HINSTANCE hPrevInst,
    LPTSTR lpszCmdLine, int nCmdShow)
{
    g_hInst = hInst;

    if (!RegisterClasses(hInst)) return FALSE;

    HWND hMainWnd = CreateMainWindow(hInst, nCmdShow);
    if (!hMainWnd) return FALSE;

    MSG Msg;
    while (GetMessage(&Msg, NULL, 0, 0))
    {
        TranslateMessage(&Msg);
        DispatchMessage(&Msg);
    }
    return (int)Msg.wParam;
}

// Регистрация классов
BOOL RegisterClasses(HINSTANCE hInst)
{
    WNDCLASSEX wc;

    // Главное окно
    memset(&wc, 0, sizeof(wc));
    wc.cbSize = sizeof(WNDCLASSEX);
    wc.lpszClassName = lpszMainClass;
    wc.style = CS_HREDRAW | CS_VREDRAW;
    wc.lpfnWndProc = MainWndProc;
    wc.hInstance = hInst;
    wc.hIcon = LoadIcon(NULL, IDI_APPLICATION);
    wc.hCursor = LoadCursor(NULL, IDC_ARROW);
    wc.hbrBackground = (HBRUSH)(COLOR_WINDOW + 1);
    if (!RegisterClassEx(&wc)) return FALSE;

    // Окно-рамка (дочернее, без заголовка, только рамка)
    memset(&wc, 0, sizeof(wc));
    wc.cbSize = sizeof(WNDCLASSEX);
    wc.lpszClassName = lpszFrameClass;
    wc.style = CS_HREDRAW | CS_VREDRAW;
    wc.lpfnWndProc = FrameWndProc;
    wc.hInstance = hInst;
    wc.hCursor = LoadCursor(NULL, IDC_CROSS);
    wc.hbrBackground = (HBRUSH)(COLOR_WINDOW + 1);
    if (!RegisterClassEx(&wc)) return FALSE;

    return TRUE;
}

// Создание главного окна
HWND CreateMainWindow(HINSTANCE hInst, int nCmdShow)
{
    HWND hwnd = CreateWindowEx(0,
        lpszMainClass, lpszAppName,
        WS_OVERLAPPEDWINDOW,
        100, 100, 700, 500,
        NULL, NULL, hInst, NULL);

    if (!hwnd) return NULL;

    ShowWindow(hwnd, nCmdShow);
    UpdateWindow(hwnd);

    // Создаём дочернее окно-рамку
    hFrameWnd = CreateWindowEx(WS_EX_CLIENTEDGE,
        lpszFrameClass, NULL,
        WS_CHILD | WS_VISIBLE | WS_BORDER,
        frameX, frameY, frameCX, frameCY,
        hwnd, NULL, hInst, NULL);

    return hwnd;
}

// Обработчик главного окна
LRESULT WINAPI MainWndProc(HWND hwnd, UINT msg, WPARAM wParam, LPARAM lParam)
{
    switch (msg)
    {
    case WM_CREATE:
        DrawFrameCoords(hwnd);
        return 0;

    case WM_PAINT:
    {
        PAINTSTRUCT ps;
        HDC hdc = BeginPaint(hwnd, &ps);

        // Подсказки
        SetBkColor(hdc, GetSysColor(COLOR_WINDOW));
        SetTextColor(hdc, RGB(0, 0, 0));
        TextOut(hdc, 10, 10, TEXT("S - left   D - right   X - up   C - down"), 40);
        TextOut(hdc, 10, 30, TEXT("F2 - enable drawing    F3 - disable drawing"), 43);

        TCHAR modeStr[60];
        wsprintf(modeStr, TEXT("Drawing mode: %s        "), fDrawMode ? TEXT("ON (hold LMB in frame)") : TEXT("OFF"));
        SetTextColor(hdc, fDrawMode ? RGB(0, 150, 0) : RGB(200, 0, 0));
        TextOut(hdc, 10, 50, modeStr, lstrlen(modeStr));

        EndPaint(hwnd, &ps);

        DrawFrameCoords(hwnd);
        return 0;
    }

    case WM_KEYDOWN:
    {
        UINT vk = (UINT)wParam;
        BOOL moved = FALSE;

        // S - влево, D - вправо, X - вверх, C - вниз
        if (vk == 'S') { frameX -= D; moved = TRUE; }
        if (vk == 'D') { frameX += D; moved = TRUE; }
        if (vk == 'X') { frameY -= D; moved = TRUE; }
        if (vk == 'C') { frameY += D; moved = TRUE; }

        if (moved && hFrameWnd)
        {
            // Перемещаем окно-рамку
            SetWindowPos(hFrameWnd, NULL,
                frameX, frameY, 0, 0,
                SWP_NOSIZE | SWP_NOZORDER);
            DrawFrameCoords(hwnd);
        }

        // F2 - включить режим рисования
        if (vk == VK_F2)
        {
            fDrawMode = TRUE;
            InvalidateRect(hwnd, NULL, FALSE);
        }

        // F3 - выключить режим рисования
        if (vk == VK_F3)
        {
            fDrawMode = FALSE;
            fDrawing = FALSE;
            InvalidateRect(hwnd, NULL, FALSE);
        }

        return 0;
    }

    case WM_SIZE:
        DrawFrameCoords(hwnd);
        return 0;

    case WM_DESTROY:
        PostQuitMessage(0);
        return 0;
    }

    return DefWindowProc(hwnd, msg, wParam, lParam);
}

// Обработчик окна-рамки
LRESULT WINAPI FrameWndProc(HWND hwnd, UINT msg, WPARAM wParam, LPARAM lParam)
{
    switch (msg)
    {
    case WM_LBUTTONDOWN:
        if (fDrawMode)
        {
            fDrawing = TRUE;
            SetCapture(hwnd);
            mouseMoveCount = 0;
        }
        return 0;

    case WM_LBUTTONUP:
        if (fDrawing)
        {
            fDrawing = FALSE;
            ReleaseCapture();
        }
        return 0;

    case WM_MOUSEMOVE:
        if (fDrawMode && fDrawing)
        {
            mouseMoveCount++;

            // Рисуем маркер только для каждого N-го сообщения
            if (mouseMoveCount % N == 0)
            {
                int x = GET_X_LPARAM(lParam);
                int y = GET_Y_LPARAM(lParam);

                HDC hdc = GetDC(hwnd);
                DrawTriangleMarker(hdc, x, y);
                ReleaseDC(hwnd, hdc);
            }
        }
        return 0;

    case WM_PAINT:
    {
        PAINTSTRUCT ps;
        HDC hdc = BeginPaint(hwnd, &ps);
        // Рамка чистая — трасса не сохраняется при перерисовке
        // (для сохранения нужен отдельный буфер)
        EndPaint(hwnd, &ps);
        return 0;
    }
    }

    return DefWindowProc(hwnd, msg, wParam, lParam);
}