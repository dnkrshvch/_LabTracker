// main_handle_msg.cpp — Задание 4: вариант с HANDLE_MSG и Message Crackers
// Та же логика, что в main.cpp, но оконная процедура переписана с макросом HANDLE_MSG

#include <windows.h>
#include <windowsx.h>   // HANDLE_MSG, GET_WM_COMMAND_ID, GET_WM_COMMAND_HWND и т.д.
#include "Resource.h"
#include <tchar.h>

// ============================================================
// Прототипы обработчиков (Message Crackers)
// ============================================================
BOOL  Cls_OnCreate    (HWND hWnd, LPCREATESTRUCT lpcs);
void  Cls_OnDestroy   (HWND hWnd);
void  Cls_OnCommand   (HWND hWnd, int id, HWND hWndCtl, UINT codeNotify);
void  Cls_OnPaint     (HWND hWnd);
void  Cls_OnMenuSelect(HWND hWnd, HMENU hMenu, int item, HMENU hMenuPopup, UINT flags);
void  Cls_OnRButtonDown(HWND hWnd, BOOL fDoubleClick, int x, int y, UINT keyFlags);

// Прототип оконной процедуры
LRESULT CALLBACK Pr3_WndProc(HWND, UINT, WPARAM, LPARAM);

// ============================================================
// Глобальные переменные
// ============================================================
LPCTSTR g_lpszClassName        = _T("sp_pr2_class_hm");
LPCTSTR g_lpszApplicationTitle = _T("Main app window (HANDLE_MSG)");
LPCTSTR g_lpszAppText          = _T("A list element of 7 colors:");

HWND g_hButton  = NULL;
HWND g_hListBox = NULL;

TCHAR     g_selectedColorName[50] = _T("");
COLORREF  g_selectedColor         = RGB(0, 0, 0);

HMENU g_hMainMenu = NULL;

// ============================================================
// WinMain
// ============================================================
int APIENTRY wWinMain(HINSTANCE hInstance, HINSTANCE /*hPrevInstance*/,
                      LPTSTR /*lpszCmdLine*/, int nCmdShow)
{
    WNDCLASSEX wcex   = { 0 };
    wcex.cbSize        = sizeof(WNDCLASSEX);
    wcex.lpfnWndProc   = Pr3_WndProc;
    wcex.lpszClassName = g_lpszClassName;
    wcex.hIcon         = LoadIcon(hInstance, MAKEINTRESOURCE(IDI_ICON1));
    wcex.hIconSm       = LoadIcon(hInstance, MAKEINTRESOURCE(IDI_SMALL));
    wcex.hbrBackground = CreateSolidBrush(RGB(255, 192, 203));
    RegisterClassEx(&wcex);

    g_hMainMenu = LoadMenu(hInstance, MAKEINTRESOURCE(IDR_MENU1));

    HWND hWnd = CreateWindow(
        g_lpszClassName,
        g_lpszApplicationTitle,
        WS_OVERLAPPEDWINDOW,
        CW_USEDEFAULT, CW_USEDEFAULT,
        550, 400,
        nullptr, g_hMainMenu, hInstance, nullptr);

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

// ============================================================
// Оконная процедура — теперь использует HANDLE_MSG
// ============================================================
LRESULT CALLBACK Pr3_WndProc(HWND hWnd, UINT message,
                              WPARAM wParam, LPARAM lParam)
{
    switch (message)
    {
        // Макрос HANDLE_MSG(hwnd, msg, fn) разворачивается в:
        //   case msg: return HANDLE_##msg(hwnd, wParam, lParam, fn)
        // где HANDLE_WM_CREATE, HANDLE_WM_COMMAND и т.д. — из windowsx.h.
        // Они «взламывают» (crack) параметры wParam/lParam и передают
        // типизированные аргументы в обработчик.

        HANDLE_MSG(hWnd, WM_CREATE,     Cls_OnCreate);
        HANDLE_MSG(hWnd, WM_DESTROY,    Cls_OnDestroy);
        HANDLE_MSG(hWnd, WM_COMMAND,    Cls_OnCommand);
        HANDLE_MSG(hWnd, WM_PAINT,      Cls_OnPaint);
        HANDLE_MSG(hWnd, WM_MENUSELECT, Cls_OnMenuSelect);
        HANDLE_MSG(hWnd, WM_RBUTTONDOWN,Cls_OnRButtonDown);
    }
    return DefWindowProc(hWnd, message, wParam, lParam);
}

// ============================================================
// Вспомогательная функция: состояние команды меню
// ============================================================
static UINT GetMenuCommandState(HMENU hMenu, UINT uID)
{
    MENUITEMINFO mii = { 0 };
    mii.cbSize = sizeof(MENUITEMINFO);
    mii.fMask  = MIIM_STATE;
    GetMenuItemInfo(hMenu, uID, FALSE, &mii);
    return mii.fState;
}

// ============================================================
// Обработчик WM_CREATE
// Сигнатура задаётся windowsx.h: BOOL OnCreate(HWND, LPCREATESTRUCT)
// ============================================================
BOOL Cls_OnCreate(HWND hWnd, LPCREATESTRUCT lpcs)
{
    HINSTANCE hInst = lpcs->hInstance;

    g_hButton = CreateWindow(
        _T("BUTTON"), _T("Exit"),
        WS_CHILD | WS_VISIBLE | BS_PUSHBUTTON | BS_CENTER | BS_VCENTER,
        400, 320, 100, 35,
        hWnd, (HMENU)IDC_BUTTON_EXIT, hInst, NULL);

    g_hListBox = CreateWindow(
        _T("LISTBOX"), NULL,
        WS_CHILD | WS_VISIBLE | LBS_STANDARD,
        20, 70, 180, 150,
        hWnd, (HMENU)IDC_LISTBOX_COLORS, hInst, NULL);

    const LPCTSTR colors[] = {
        _T("Black"), _T("Dark Blue"), _T("Green"), _T("Purple"),
        _T("Red"), _T("Turquoise"), _T("Yellow")
    };
    for (int i = 0; i < 7; i++)
        SendMessage(g_hListBox, LB_ADDSTRING, 0, (LPARAM)colors[i]);

    // Задание 3, п.1 — динамическая вставка "Закрыть документ"
    HMENU hFileMenu = GetSubMenu(g_hMainMenu, 0);
    InsertMenu(hFileMenu, 2,
               MF_BYPOSITION | MF_STRING,
               IDM_FILE_CLOSEDOC, _T("&Закрыть документ"));
    DrawMenuBar(hWnd);

    return TRUE; // обязательно TRUE, иначе окно не создастся
}

// ============================================================
// Обработчик WM_DESTROY
// Сигнатура: void OnDestroy(HWND)
// ============================================================
void Cls_OnDestroy(HWND /*hWnd*/)
{
    PostQuitMessage(5);
}

// ============================================================
// Обработчик WM_COMMAND
// Сигнатура: void OnCommand(HWND, int id, HWND hWndCtl, UINT codeNotify)
// ============================================================
void Cls_OnCommand(HWND hWnd, int id, HWND /*hWndCtl*/, UINT codeNotify)
{
    switch (id)
    {
    case IDC_BUTTON_EXIT:
        DestroyWindow(hWnd);
        break;

    case IDC_LISTBOX_COLORS:
        if (codeNotify == LBN_SELCHANGE)
        {
            int index = (int)SendMessage(g_hListBox, LB_GETCURSEL, 0, 0);
            SendMessage(g_hListBox, LB_GETTEXT, index, (LPARAM)g_selectedColorName);

            const COLORREF clrTable[] = {
                RGB(0,0,0), RGB(0,0,255), RGB(50,220,60),
                RGB(180,0,255), RGB(255,0,0), RGB(20,220,230), RGB(255,255,0)
            };
            if (index >= 0 && index < 7)
                g_selectedColor = clrTable[index];

            InvalidateRect(hWnd, NULL, TRUE);
        }
        break;

    // ---- Файл ----
    case IDM_FILE_NEW:
        MessageBox(hWnd, _T("Выбрана команда 'Создать'"),
                   _T("Меню Файл"), MB_OK | MB_ICONINFORMATION);
        {
            HMENU hEditMenu = GetSubMenu(g_hMainMenu, 1);
            EnableMenuItem(hEditMenu, IDM_EDIT_SELECT, MF_BYCOMMAND | MF_ENABLED);
            DrawMenuBar(hWnd);
        }
        break;

    case IDM_FILE_OPEN:
        MessageBox(hWnd, _T("Выбрана команда 'Открыть'"),
                   _T("Меню Файл"), MB_OK | MB_ICONINFORMATION);
        break;

    case IDM_FILE_CLOSEDOC:
        MessageBox(hWnd, _T("Выбрана команда 'Закрыть документ'"),
                   _T("Меню Файл"), MB_OK | MB_ICONINFORMATION);
        {
            HMENU hEditMenu = GetSubMenu(g_hMainMenu, 1);
            EnableMenuItem(hEditMenu, IDM_EDIT_SELECT, MF_BYCOMMAND | MF_GRAYED);
            EnableMenuItem(hEditMenu, IDM_EDIT_CUT,    MF_BYCOMMAND | MF_GRAYED);
            EnableMenuItem(hEditMenu, IDM_EDIT_COPY,   MF_BYCOMMAND | MF_GRAYED);
            EnableMenuItem(hEditMenu, IDM_EDIT_PASTE,  MF_BYCOMMAND | MF_GRAYED);
            DrawMenuBar(hWnd);
        }
        break;

    case IDM_FILE_EXIT:
        DestroyWindow(hWnd);
        break;

    // ---- Правка ----
    case IDM_EDIT_SELECT:
        MessageBox(hWnd, _T("Выбрана команда 'Выделить'"),
                   _T("Меню Правка"), MB_OK | MB_ICONINFORMATION);
        {
            HMENU hEditMenu = GetSubMenu(g_hMainMenu, 1);
            EnableMenuItem(hEditMenu, IDM_EDIT_COPY, MF_BYCOMMAND | MF_ENABLED);
            DrawMenuBar(hWnd);
        }
        break;

    case IDM_EDIT_CUT:
        MessageBox(hWnd, _T("Выбрана команда 'Вырезать'"),
                   _T("Меню Правка"), MB_OK | MB_ICONINFORMATION);
        break;

    case IDM_EDIT_COPY:
        MessageBox(hWnd, _T("Выбрана команда 'Копировать'"),
                   _T("Меню Правка"), MB_OK | MB_ICONINFORMATION);
        break;

    case IDM_EDIT_PASTE:
        MessageBox(hWnd, _T("Выбрана команда 'Вставить'"),
                   _T("Меню Правка"), MB_OK | MB_ICONINFORMATION);
        break;

    // ---- Справка ----
    case IDM_HELP_HELP:
        MessageBox(hWnd, _T("Выбрана команда 'Помощь'"),
                   _T("Меню Справка"), MB_OK | MB_ICONINFORMATION);
        break;

    case IDM_HELP_ABOUT:
        MessageBox(hWnd,
                   _T("Учебное приложение Win32\nЗадания 2-4 (HANDLE_MSG)"),
                   _T("О программе"), MB_OK | MB_ICONINFORMATION);
        break;

    default:
    {
        TCHAR buf[128];
        _stprintf_s(buf, _T("Команда с идентификатором %d не реализована"), id);
        MessageBox(hWnd, buf, _T("WM_COMMAND"), MB_OK | MB_ICONWARNING);
    }
    break;
    }
}

// ============================================================
// Обработчик WM_PAINT
// Сигнатура: void OnPaint(HWND)
// ============================================================
void Cls_OnPaint(HWND hWnd)
{
    PAINTSTRUCT ps;
    HDC hdc = BeginPaint(hWnd, &ps);

    TextOut(hdc, 10, 10, g_lpszAppText, lstrlen(g_lpszAppText));

    SetTextColor(hdc, g_selectedColor);
    SetBkMode(hdc, TRANSPARENT);
    TextOut(hdc, 250, 120, g_selectedColorName, lstrlen(g_selectedColorName));

    EndPaint(hWnd, &ps);
}

// ============================================================
// Обработчик WM_MENUSELECT
// Сигнатура (windowsx.h):
//   void OnMenuSelect(HWND, HMENU, int item, HMENU hMenuPopup, UINT flags)
// ============================================================
void Cls_OnMenuSelect(HWND hWnd, HMENU /*hMenu*/, int item,
                      HMENU /*hMenuPopup*/, UINT flags)
{
    TCHAR szHint[300] = _T("");
    HINSTANCE hInst   = (HINSTANCE)GetWindowLongPtr(hWnd, GWLP_HINSTANCE);

    // Загружаем строку подсказки только для команд (не разделители, не подменю)
    if (!(flags & MF_SEPARATOR) && !(flags & MF_POPUP))
        LoadString(hInst, (UINT)item, szHint, 300);

    LPCTSTR lpszClear =
        _T("                                                  ");

    HDC  hdc = GetDC(hWnd);
    RECT rc;
    GetClientRect(hWnd, &rc);

    TextOut(hdc, rc.left + 10, rc.bottom - 30,
            lpszClear, lstrlen(lpszClear));

    if (lstrlen(szHint) > 0)
        TextOut(hdc, rc.left + 10, rc.bottom - 30,
                szHint, lstrlen(szHint));

    ReleaseDC(hWnd, hdc);
}

// ============================================================
// Обработчик WM_RBUTTONDOWN
// Сигнатура: void OnRButtonDown(HWND, BOOL fDoubleClick, int x, int y, UINT)
// ============================================================
void Cls_OnRButtonDown(HWND hWnd, BOOL /*fDoubleClick*/,
                       int x, int y, UINT /*keyFlags*/)
{
    HMENU hPopup = CreatePopupMenu();

    HMENU hEditMenu = GetSubMenu(g_hMainMenu, 1);
    UINT stateSelect = GetMenuCommandState(hEditMenu, IDM_EDIT_SELECT);
    UINT stateCopy   = GetMenuCommandState(hEditMenu, IDM_EDIT_COPY);

    AppendMenu(hPopup, MF_STRING | stateSelect, IDM_EDIT_SELECT, _T("&Выделить"));
    AppendMenu(hPopup, MF_STRING | stateCopy,   IDM_EDIT_COPY,   _T("&Копировать"));

    POINT pt = { x, y };
    ClientToScreen(hWnd, &pt);
    TrackPopupMenu(hPopup, TPM_LEFTALIGN | TPM_RIGHTBUTTON,
                   pt.x, pt.y, 0, hWnd, NULL);
    DestroyMenu(hPopup);
}
