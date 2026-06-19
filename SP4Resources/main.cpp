// main.cpp — Задания 2, 3 (без HANDLE_MSG)
// Win32 API, Unicode/TCHAR

#include <windows.h>
#include "Resource.h"
#include <tchar.h>

// ============================================================
// Прототип оконной процедуры
// ============================================================
LRESULT CALLBACK Pr3_WndProc(HWND, UINT, WPARAM, LPARAM);

// ============================================================
// Глобальные переменные
// ============================================================
LPCTSTR g_lpszClassName        = _T("sp_pr2_class");
LPCTSTR g_lpszApplicationTitle = _T("Main app window");
LPCTSTR g_lpszAppText          = _T("A list element of 7 colors:");

HWND g_hButton  = NULL;
HWND g_hListBox = NULL;

TCHAR     g_selectedColorName[50] = _T("");
COLORREF  g_selectedColor         = RGB(0, 0, 0);

// Дескриптор главного меню (для доступа из WM_RBUTTONDOWN)
HMENU g_hMainMenu = NULL;

// ============================================================
// WinMain
// ============================================================
int APIENTRY wWinMain(HINSTANCE hInstance, HINSTANCE /*hPrevInstance*/,
                      LPTSTR /*lpszCmdLine*/, int nCmdShow)
{
    // --- Регистрация класса окна ---
    WNDCLASSEX wcex   = { 0 };
    wcex.cbSize        = sizeof(WNDCLASSEX);
    wcex.lpfnWndProc   = Pr3_WndProc;
    wcex.lpszClassName = g_lpszClassName;
    wcex.hIcon         = LoadIcon(hInstance, MAKEINTRESOURCE(IDI_ICON1));
    wcex.hIconSm       = LoadIcon(hInstance, MAKEINTRESOURCE(IDI_SMALL));
    wcex.hbrBackground = CreateSolidBrush(RGB(255, 192, 203));
    // Меню НЕ задаём через wcex.lpszMenuName — подключаем через LoadMenu ниже
    RegisterClassEx(&wcex);

    // --- Загрузка меню через LoadMenu ---
    g_hMainMenu = LoadMenu(hInstance, MAKEINTRESOURCE(IDR_MENU1));

    // --- Создание главного окна ---
    HWND hWnd = CreateWindow(
        g_lpszClassName,
        g_lpszApplicationTitle,
        WS_OVERLAPPEDWINDOW,
        CW_USEDEFAULT, CW_USEDEFAULT,
        550, 400,
        nullptr,
        g_hMainMenu,   // передаём загруженное меню
        hInstance,
        nullptr);

    ShowWindow(hWnd, nCmdShow);
    UpdateWindow(hWnd);

    // --- Загрузка таблицы акселераторов ---
    HACCEL hAccel = LoadAccelerators(hInstance, MAKEINTRESOURCE(IDR_ACCELERATOR1));

    // --- Цикл сообщений с обработкой акселераторов ---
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
// Вспомогательная функция: возвращает состояние команды меню
// (используется для контекстного меню Задание 3)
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
// Оконная процедура
// ============================================================
LRESULT CALLBACK Pr3_WndProc(HWND hWnd, UINT message,
                              WPARAM wParam, LPARAM lParam)
{
    switch (message)
    {
    // ----------------------------------------------------------
    // WM_CREATE — инициализация дочерних элементов
    //             + динамическая вставка "Закрыть документ" (Задание 3, п.1)
    // ----------------------------------------------------------
    case WM_CREATE:
    {
        HINSTANCE hInst = ((LPCREATESTRUCT)lParam)->hInstance;

        // Кнопка "Exit"
        g_hButton = CreateWindow(
            _T("BUTTON"), _T("Exit"),
            WS_CHILD | WS_VISIBLE | BS_PUSHBUTTON | BS_CENTER | BS_VCENTER,
            400, 320, 100, 35,
            hWnd, (HMENU)IDC_BUTTON_EXIT,
            hInst, NULL);

        // Список цветов
        g_hListBox = CreateWindow(
            _T("LISTBOX"), NULL,
            WS_CHILD | WS_VISIBLE | LBS_STANDARD,
            20, 70, 180, 150,
            hWnd, (HMENU)IDC_LISTBOX_COLORS,
            hInst, NULL);

        SendMessage(g_hListBox, LB_ADDSTRING, 0, (LPARAM)_T("Black"));
        SendMessage(g_hListBox, LB_ADDSTRING, 0, (LPARAM)_T("Dark Blue"));
        SendMessage(g_hListBox, LB_ADDSTRING, 0, (LPARAM)_T("Green"));
        SendMessage(g_hListBox, LB_ADDSTRING, 0, (LPARAM)_T("Purple"));
        SendMessage(g_hListBox, LB_ADDSTRING, 0, (LPARAM)_T("Red"));
        SendMessage(g_hListBox, LB_ADDSTRING, 0, (LPARAM)_T("Turquoise"));
        SendMessage(g_hListBox, LB_ADDSTRING, 0, (LPARAM)_T("Yellow"));

        // --- Задание 3, п.1: вставка "Закрыть документ" в меню "Файл" ---
        // Находим подменю "Файл" (позиция 0 в главном меню)
        HMENU hFileMenu = GetSubMenu(g_hMainMenu, 0);
        // Вставляем перед пунктом "Выход" (позиция 2 — после разделителя)
        InsertMenu(hFileMenu,
                   2,                          // позиция (0-based)
                   MF_BYPOSITION | MF_STRING,
                   IDM_FILE_CLOSEDOC,
                   _T("&Закрыть документ"));
        // Обновляем строку меню окна
        DrawMenuBar(hWnd);
        break;
    }

    // ----------------------------------------------------------
    // WM_COMMAND — обработка команд меню и элементов управления
    // ----------------------------------------------------------
    case WM_COMMAND:
    {
        int id = LOWORD(wParam);
        switch (id)
        {
        // ---- Кнопка Exit ----
        case IDC_BUTTON_EXIT:
            DestroyWindow(hWnd);
            return 0;

        // ---- Список цветов ----
        case IDC_LISTBOX_COLORS:
            if (HIWORD(wParam) == LBN_SELCHANGE)
            {
                int index = (int)SendMessage(g_hListBox, LB_GETCURSEL, 0, 0);
                SendMessage(g_hListBox, LB_GETTEXT, index, (LPARAM)g_selectedColorName);

                const COLORREF colors[] = {
                    RGB(0,   0,   0),   // Black
                    RGB(0,   0, 255),   // Dark Blue
                    RGB(50, 220,  60),  // Green
                    RGB(180,  0, 255),  // Purple
                    RGB(255,  0,   0),  // Red
                    RGB(20, 220, 230),  // Turquoise
                    RGB(255,255,   0),  // Yellow
                };
                if (index >= 0 && index < 7)
                    g_selectedColor = colors[index];

                InvalidateRect(hWnd, NULL, TRUE);
            }
            return 0;

        // ---- Меню Файл ----
        case IDM_FILE_NEW:
        {
            MessageBox(hWnd, _T("Выбрана команда 'Создать'"),
                       _T("Меню Файл"), MB_OK | MB_ICONINFORMATION);

            // Задание 3, п.2: делаем доступной "Выделить" в меню "Правка"
            HMENU hEditMenu = GetSubMenu(g_hMainMenu, 1);
            EnableMenuItem(hEditMenu, IDM_EDIT_SELECT, MF_BYCOMMAND | MF_ENABLED);
            DrawMenuBar(hWnd);
            return 0;
        }
        case IDM_FILE_OPEN:
            MessageBox(hWnd, _T("Выбрана команда 'Открыть'"),
                       _T("Меню Файл"), MB_OK | MB_ICONINFORMATION);
            return 0;

        case IDM_FILE_CLOSEDOC:
        {
            MessageBox(hWnd, _T("Выбрана команда 'Закрыть документ'"),
                       _T("Меню Файл"), MB_OK | MB_ICONINFORMATION);

            // Задание 3, п.4: делаем все команды "Правка" недоступными
            HMENU hEditMenu = GetSubMenu(g_hMainMenu, 1);
            EnableMenuItem(hEditMenu, IDM_EDIT_SELECT, MF_BYCOMMAND | MF_GRAYED);
            EnableMenuItem(hEditMenu, IDM_EDIT_CUT,    MF_BYCOMMAND | MF_GRAYED);
            EnableMenuItem(hEditMenu, IDM_EDIT_COPY,   MF_BYCOMMAND | MF_GRAYED);
            EnableMenuItem(hEditMenu, IDM_EDIT_PASTE,  MF_BYCOMMAND | MF_GRAYED);
            DrawMenuBar(hWnd);
            return 0;
        }
        case IDM_FILE_EXIT:
            DestroyWindow(hWnd);
            return 0;

        // ---- Меню Правка ----
        case IDM_EDIT_SELECT:
        {
            MessageBox(hWnd, _T("Выбрана команда 'Выделить'"),
                       _T("Меню Правка"), MB_OK | MB_ICONINFORMATION);

            // Задание 3, п.3: делаем "Копировать" доступной
            HMENU hEditMenu = GetSubMenu(g_hMainMenu, 1);
            EnableMenuItem(hEditMenu, IDM_EDIT_COPY, MF_BYCOMMAND | MF_ENABLED);
            DrawMenuBar(hWnd);
            return 0;
        }
        case IDM_EDIT_CUT:
            MessageBox(hWnd, _T("Выбрана команда 'Вырезать'"),
                       _T("Меню Правка"), MB_OK | MB_ICONINFORMATION);
            return 0;

        case IDM_EDIT_COPY:
            MessageBox(hWnd, _T("Выбрана команда 'Копировать'"),
                       _T("Меню Правка"), MB_OK | MB_ICONINFORMATION);
            return 0;

        case IDM_EDIT_PASTE:
            MessageBox(hWnd, _T("Выбрана команда 'Вставить'"),
                       _T("Меню Правка"), MB_OK | MB_ICONINFORMATION);
            return 0;

        // ---- Меню Справка ----
        case IDM_HELP_HELP:
            MessageBox(hWnd, _T("Выбрана команда 'Помощь'"),
                       _T("Меню Справка"), MB_OK | MB_ICONINFORMATION);
            return 0;

        case IDM_HELP_ABOUT:
            MessageBox(hWnd,
                       _T("Учебное приложение Win32\nЗадания 2-4"),
                       _T("О программе"), MB_OK | MB_ICONINFORMATION);
            return 0;

        // ---- Неизвестная команда ----
        default:
        {
            TCHAR buf[128];
            _stprintf_s(buf, _T("Команда с идентификатором %d не реализована"), id);
            MessageBox(hWnd, buf, _T("WM_COMMAND"), MB_OK | MB_ICONWARNING);
            return 0;
        }
        } // switch id
        break;
    } // case WM_COMMAND

    // ----------------------------------------------------------
    // WM_MENUSELECT — вывод подсказки внизу окна (Задание 2, п.11)
    // ----------------------------------------------------------
    case WM_MENUSELECT:
    {
        TCHAR szHint[300] = _T("");
        HINSTANCE hInst = (HINSTANCE)GetWindowLongPtr(hWnd, GWLP_HINSTANCE);

        UINT uCmdID = LOWORD(wParam);
        UINT uFlags = HIWORD(wParam);

        // Загружаем строку подсказки из таблицы строк по ID команды
        if (!(uFlags & MF_SEPARATOR) && !(uFlags & MF_POPUP))
        {
            LoadString(hInst, uCmdID, szHint, 300);
        }

        // Заглушка для очистки (пробелы), затем вывод подсказки
        LPCTSTR lpszClear = _T("                                                  ");
        HDC hdc = GetDC(hWnd);
        RECT rc;
        GetClientRect(hWnd, &rc);

        // Очищаем строку подсказки
        TextOut(hdc, rc.left + 10, rc.bottom - 30,
                lpszClear, lstrlen(lpszClear));

        // Выводим новую подсказку
        if (lstrlen(szHint) > 0)
            TextOut(hdc, rc.left + 10, rc.bottom - 30,
                    szHint, lstrlen(szHint));

        ReleaseDC(hWnd, hdc);
        return 0;
    }

    // ----------------------------------------------------------
    // WM_RBUTTONDOWN — контекстное меню (Задание 3)
    // ----------------------------------------------------------
    case WM_RBUTTONDOWN:
    {
        // Создаём плавающее (popup) меню
        HMENU hPopup = CreatePopupMenu();

        // Получаем текущее состояние команд из основного меню "Правка"
        HMENU hEditMenu = GetSubMenu(g_hMainMenu, 1);

        UINT stateSelect = GetMenuCommandState(hEditMenu, IDM_EDIT_SELECT);
        UINT stateCopy   = GetMenuCommandState(hEditMenu, IDM_EDIT_COPY);

        // Добавляем команды в popup с тем же состоянием
        AppendMenu(hPopup, MF_STRING | stateSelect, IDM_EDIT_SELECT, _T("&Выделить"));
        AppendMenu(hPopup, MF_STRING | stateCopy,   IDM_EDIT_COPY,   _T("&Копировать"));

        // Переводим координаты клика в экранные
        POINT pt = { LOWORD(lParam), HIWORD(lParam) };
        ClientToScreen(hWnd, &pt);

        TrackPopupMenu(hPopup, TPM_LEFTALIGN | TPM_RIGHTBUTTON,
                       pt.x, pt.y, 0, hWnd, NULL);
        DestroyMenu(hPopup);
        return 0;
    }

    // ----------------------------------------------------------
    // WM_PAINT
    // ----------------------------------------------------------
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

    // ----------------------------------------------------------
    // WM_DESTROY
    // ----------------------------------------------------------
    case WM_DESTROY:
        PostQuitMessage(5);
        return 0;

    } // switch message

    return DefWindowProc(hWnd, message, wParam, lParam);
}
