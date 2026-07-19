// Лабораторная работа №7. Тема: Графический вывод.
// Вариант 4.
//
// Таблица 1 (шрифт):   Times New Roman, 36 пт, Жирный курсив, цвет Серый
// Таблица 2 (фигура):  номер фигуры 2, толщина линии 1, R = A/2, A = 100,
//                       цвет контура - Зелёный, цвет закраски - Синий,
//                       штриховка в таблице 2 не задана => берётся штриховка
//                       по образцу фигуры 2 из таблицы 3 (диагональная сетка).
//
// Пункт 1: вывод в окно текста (ФИО) заданным шрифтом + вывод фигуры.
// Пункт 2: тот же вывод, но записанный в улучшенный метафайл (EMF) с
//          возможностью последующего воспроизведения.
// Пункт 3: вывод растрового изображения из ресурсов приложения в диалоговое окно.
//
#include "framework.h"
#include "SP7_GraphicOutput.h"

#define MAX_LOADSTRING 100

// Глобальные переменные
HINSTANCE hInst;
TCHAR szTitle[MAX_LOADSTRING];
TCHAR szWindowClass[MAX_LOADSTRING];

HENHMETAFILE g_hEMF = NULL;           // хендл воспроизводимого метафайла
TCHAR        g_szMetafilePath[MAX_PATH] = { 0 };
BOOL         g_bPlaybackMode = FALSE; // TRUE => WM_PAINT воспроизводит метафайл

// Прототипы
ATOM                MyRegisterClass(HINSTANCE hInstance);
BOOL                InitInstance(HINSTANCE, int);
LRESULT CALLBACK    WndProc(HWND, UINT, WPARAM, LPARAM);
INT_PTR CALLBACK    About(HWND, UINT, WPARAM, LPARAM);
INT_PTR CALLBACK    ImageDlgProc(HWND, UINT, WPARAM, LPARAM);

void DrawScene(HDC hdc, const RECT& rc);
void SaveSceneToMetafile(HWND hwnd);
void PlaySceneMetafile(HWND hwnd);


int APIENTRY _tWinMain(_In_ HINSTANCE hInstance,
                     _In_opt_ HINSTANCE hPrevInstance,
                     _In_ LPTSTR    lpCmdLine,
                     _In_ int       nCmdShow)
{
    UNREFERENCED_PARAMETER(hPrevInstance);
    UNREFERENCED_PARAMETER(lpCmdLine);

    LoadString(hInstance, IDS_APP_TITLE, szTitle, MAX_LOADSTRING);
    LoadString(hInstance, IDC_SP7GRAPHICOUTPUT, szWindowClass, MAX_LOADSTRING);
    MyRegisterClass(hInstance);

    // Путь для сохранения метафайла - временная папка пользователя
    GetTempPath(MAX_PATH, g_szMetafilePath);
    lstrcat(g_szMetafilePath, TEXT("SP7_LB7.emf"));

    if (!InitInstance(hInstance, nCmdShow))
    {
        return FALSE;
    }

    MSG msg;
    while (GetMessage(&msg, nullptr, 0, 0))
    {
        TranslateMessage(&msg);
        DispatchMessage(&msg);
    }

    if (g_hEMF) DeleteEnhMetaFile(g_hEMF);
    return (int)msg.wParam;
}

ATOM MyRegisterClass(HINSTANCE hInstance)
{
    WNDCLASSEX wcex;

    wcex.cbSize = sizeof(WNDCLASSEX);
    wcex.style = CS_HREDRAW | CS_VREDRAW;
    wcex.lpfnWndProc = WndProc;
    wcex.cbClsExtra = 0;
    wcex.cbWndExtra = 0;
    wcex.hInstance = hInstance;
    wcex.hIcon = LoadIcon(hInstance, MAKEINTRESOURCE(IDI_SP7GRAPHICOUTPUT));
    wcex.hCursor = LoadCursor(nullptr, IDC_ARROW);
    wcex.hbrBackground = (HBRUSH)(COLOR_WINDOW + 1);
    wcex.lpszMenuName = MAKEINTRESOURCE(IDC_SP7GRAPHICOUTPUT);
    wcex.lpszClassName = szWindowClass;
    wcex.hIconSm = LoadIcon(wcex.hInstance, MAKEINTRESOURCE(IDI_SMALL));

    return RegisterClassEx(&wcex);
}

BOOL InitInstance(HINSTANCE hInstance, int nCmdShow)
{
    hInst = hInstance;

    HWND hWnd = CreateWindowEx(0, szWindowClass, szTitle, WS_OVERLAPPEDWINDOW,
        CW_USEDEFAULT, 0, 900, 650, nullptr, nullptr, hInstance, nullptr);

    if (!hWnd)
    {
        return FALSE;
    }

    ShowWindow(hWnd, nCmdShow);
    UpdateWindow(hWnd);

    return TRUE;
}

// DrawScene - рисует текст (п.1а) и фигуру (п.1б) варианта 4. Функция принимает произвольный HDC, поэтому используется как для вывода на экран (WM_PAINT), так и для записи в метафайл (см. SaveSceneToMetafile).
void DrawScene(HDC hdc, const RECT& rc)
{
    // 1а. Вывод текста. Таблица 1, вариант 4: Times New Roman, размер = 36 пт, начертание = Жирный курсив, цвет = Серый
    LOGFONT lf;
    memset(&lf, 0, sizeof(lf));
    lf.lfHeight = -MulDiv(36, GetDeviceCaps(hdc, LOGPIXELSY), 72); // 36 пунктов
    lf.lfWeight = FW_BOLD;      // жирный
    lf.lfItalic = TRUE;         // курсив
    lf.lfCharSet = RUSSIAN_CHARSET;
    lf.lfOutPrecision = OUT_TT_PRECIS;
    lf.lfQuality = CLEARTYPE_QUALITY;
    lstrcpy(lf.lfFaceName, TEXT("Times New Roman"));

    HFONT hFont = CreateFontIndirect(&lf);
    HFONT hOldFont = (HFONT)SelectObject(hdc, hFont);

    SetTextColor(hdc, RGB(128, 128, 128)); // серый
    SetBkMode(hdc, TRANSPARENT);

    LPCTSTR lpszFio = TEXT("Битюкова Диана Игоревна");
    TextOut(hdc, 20, 20, lpszFio, lstrlen(lpszFio));

    SelectObject(hdc, hOldFont);
    DeleteObject(hFont);

    // 1б. Вывод фигуры. Таблица 2, вариант 4: номер фигуры = 2 (прямоугольник A x A с полукруглым верхом R), толщина линии = 1, R = A/2, A = 100, 
    // цвет контура = зелёный, цвет закраски = синий, штриховка не задана в табл.2 => берём по рисунку фигуры 2 из таблицы 3 (диагональная сетка, аналог HS_DIAGCROSS)
    const int A = 100;
    const int R = A / 2;          // R = A/2 по заданию
    const int x0 = 60;
    const int y0 = 120;           // верхняя граница описывающего прямоугольника

    HPEN hPen = CreatePen(PS_SOLID, 5, RGB(0, 128, 0));       // зелёный, толщина 1 по заданию, но ее не видно
    // HBRUSH hBrush = CreateHatchBrush(HS_DIAGCROSS, RGB(0, 0, 255)); // синяя сетчатая штриховка
    HBRUSH hBrush = CreateSolidBrush(RGB(0, 0, 255)); // сплошная синяя заливка
    HPEN hOldPen = (HPEN)SelectObject(hdc, hPen);
    HBRUSH hOldBrush = (HBRUSH)SelectObject(hdc, hBrush);

    // Фигуру строим одним контуром (path), чтобы полукруг и прямоугольник слились в единую фигуру без двойной линии на стыке.
    BeginPath(hdc);
    MoveToEx(hdc, x0, y0 + R + A, NULL);         // левый нижний угол
    LineTo(hdc, x0, y0 + R);                     // левая боковая сторона вверх
    // Верхняя часть - полуокружность (bounding box x0..x0+A, y0..y0+2R). AD_CLOCKWISE, чтобы дуга шла через верх (а не через низ) от левой радиальной точки к правой.
    SetArcDirection(hdc, AD_CLOCKWISE);
    ArcTo(hdc, x0, y0, x0 + A, y0 + 2 * R, x0, y0 + R, x0 + A, y0 + R);
    LineTo(hdc, x0 + A, y0 + R + A);             // правая боковая сторона вниз
    LineTo(hdc, x0, y0 + R + A);                 // нижняя сторона (замыкание)
    CloseFigure(hdc);
    EndPath(hdc);
    StrokeAndFillPath(hdc);

    SelectObject(hdc, hOldPen);
    SelectObject(hdc, hOldBrush);
    DeleteObject(hPen);
    DeleteObject(hBrush);

    // Подписи параметров фигуры рядом с ней
    HFONT hCapFont = (HFONT)GetStockObject(ANSI_VAR_FONT);
    HFONT hOldCap = (HFONT)SelectObject(hdc, hCapFont);
    SetTextColor(hdc, RGB(0, 0, 0));
    TCHAR sInfo[128];
    wsprintf(sInfo, TEXT("Figura 2: A=%d, R=A/2=%d, kontur zeleniy, zalivka siniy"), A, R);
    TextOut(hdc, x0, y0 + R + A + 15, sInfo, lstrlen(sInfo));
    SelectObject(hdc, hOldCap);
}

// SaveSceneToMetafile - п.2 задания: сохранение вывода в улучшенный метафайл
void SaveSceneToMetafile(HWND hwnd)
{
    HDC hdcRef = GetDC(hwnd);
    RECT rc;
    GetClientRect(hwnd, &rc);

    HDC hEmfDC = CreateEnhMetaFile(hdcRef, g_szMetafilePath, NULL,
        TEXT("SP7GraphicOutput\0LB7 - Graphics output, variant 4\0"));

    if (hEmfDC)
    {
        DrawScene(hEmfDC, rc);
        HENHMETAFILE hNewEmf = CloseEnhMetaFile(hEmfDC);

        if (g_hEMF) DeleteEnhMetaFile(g_hEMF);
        g_hEMF = hNewEmf;

        TCHAR msg[MAX_PATH+64];
        wsprintf(msg, TEXT("Метафайл сохранён:\n%s"), g_szMetafilePath);
        MessageBox(hwnd, msg, TEXT("Метафайл"), MB_OK | MB_ICONINFORMATION);
    }
    else
    {
        MessageBox(hwnd, TEXT("Не удалось создать метафайл."), TEXT("Ошибка"), MB_OK | MB_ICONERROR);
    }

    ReleaseDC(hwnd, hdcRef);
}

// PlaySceneMetafile - воспроизведение ранее сохранённого метафайла
void PlaySceneMetafile(HWND hwnd)
{
    if (!g_hEMF)
    {
        // Если в памяти хендла нет (например, после перезапуска программы), пробуем открыть метафайл с диска.
        g_hEMF = GetEnhMetaFile(g_szMetafilePath);
    }

    if (!g_hEMF)
    {
        MessageBox(hwnd,
            TEXT("Метафайл не найден. Сначала выполните \"Save to metafile\"."),
            TEXT("Метафайл"), MB_OK | MB_ICONWARNING);
        return;
    }

    g_bPlaybackMode = TRUE;
    InvalidateRect(hwnd, NULL, TRUE);
}

// ImageDlgProc - п.3 задания: вывод растрового изображения из ресурсов приложения в диалоговое окно (используется StretchBlt, как в приложении к лабораторной работе).
INT_PTR CALLBACK ImageDlgProc(HWND hDlg, UINT message, WPARAM wParam, LPARAM lParam)
{
    UNREFERENCED_PARAMETER(lParam);
    switch (message)
    {
    case WM_INITDIALOG:
        return (INT_PTR)TRUE;

    case WM_PAINT:
    {
        PAINTSTRUCT ps;
        HDC hDC = BeginPaint(hDlg, &ps);

        HANDLE hBmp = LoadImage(hInst, MAKEINTRESOURCE(IDB_IMAGE1),
            IMAGE_BITMAP, 0, 0, LR_DEFAULTSIZE);

        if (hBmp)
        {
            HDC hCompDC = CreateCompatibleDC(hDC);
            BITMAP Bmp;
            GetObject(hBmp, sizeof(BITMAP), &Bmp);
            HANDLE hOldBmp = SelectObject(hCompDC, hBmp);

            RECT rct;
            GetClientRect(hDlg, &rct);
            rct.bottom -= 30; // оставляем место под кнопку "Close"

            StretchBlt(hDC, 0, 0, rct.right, rct.bottom,
                hCompDC, 0, 0, Bmp.bmWidth, Bmp.bmHeight, SRCCOPY);

            SelectObject(hCompDC, hOldBmp);
            DeleteDC(hCompDC);
            DeleteObject(hBmp);
        }

        EndPaint(hDlg, &ps);
        return (INT_PTR)TRUE;
    }

    case WM_COMMAND:
        if (LOWORD(wParam) == IDOK || LOWORD(wParam) == IDCANCEL)
        {
            EndDialog(hDlg, LOWORD(wParam));
            return (INT_PTR)TRUE;
        }
        break;
    }
    return (INT_PTR)FALSE;
}

// WndProc
LRESULT CALLBACK WndProc(HWND hWnd, UINT message, WPARAM wParam, LPARAM lParam)
{
    switch (message)
    {
    case WM_COMMAND:
    {
        int wmId = LOWORD(wParam);
        switch (wmId)
        {
        case IDM_ABOUT:
            DialogBox(hInst, MAKEINTRESOURCE(IDD_ABOUTBOX), hWnd, About);
            break;
        case IDM_EXIT:
            DestroyWindow(hWnd);
            break;
        case IDM_DRAW_TEXTFIGURE:
            g_bPlaybackMode = FALSE;
            InvalidateRect(hWnd, NULL, TRUE);
            break;
        case IDM_METAFILE_SAVE:
            SaveSceneToMetafile(hWnd);
            break;
        case IDM_METAFILE_PLAY:
            PlaySceneMetafile(hWnd);
            break;
        case IDM_SHOW_IMAGE:
            DialogBox(hInst, MAKEINTRESOURCE(IDD_IMAGEDLG), hWnd, ImageDlgProc);
            break;
        default:
            return DefWindowProc(hWnd, message, wParam, lParam);
        }
    }
    break;

    case WM_PAINT:
    {
        PAINTSTRUCT ps;
        HDC hdc = BeginPaint(hWnd, &ps);
        RECT rc;
        GetClientRect(hWnd, &rc);

        if (g_bPlaybackMode && g_hEMF)
        {
            // п.2: воспроизведение содержимого из метафайла
            PlayEnhMetaFile(hdc, g_hEMF, &rc);
        }
        else
        {
            // п.1: обычный прямой вывод текста и фигуры
            DrawScene(hdc, rc);
        }

        EndPaint(hWnd, &ps);
    }
    break;

    case WM_DESTROY:
        PostQuitMessage(0);
        break;

    default:
        return DefWindowProc(hWnd, message, wParam, lParam);
    }
    return 0;
}

// About dialog
INT_PTR CALLBACK About(HWND hDlg, UINT message, WPARAM wParam, LPARAM lParam)
{
    UNREFERENCED_PARAMETER(lParam);
    switch (message)
    {
    case WM_INITDIALOG:
        return (INT_PTR)TRUE;

    case WM_COMMAND:
        if (LOWORD(wParam) == IDOK || LOWORD(wParam) == IDCANCEL)
        {
            EndDialog(hDlg, LOWORD(wParam));
            return (INT_PTR)TRUE;
        }
        break;
    }
    return (INT_PTR)FALSE;
}
