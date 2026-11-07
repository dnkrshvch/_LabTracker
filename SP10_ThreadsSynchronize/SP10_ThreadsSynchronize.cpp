// Задание 1: Критическая секция K16 (N = 4 * длина строки); Задание 2: Таймер T3)

#include <windows.h>
#include <tchar.h>
#include <stdio.h>
#include <string>

// Идентификаторы для элементов интерфейса (кнопок, меню и списков)
#define ID_START_THREADS    3001
#define ID_STOP_THREADS     3002
#define ID_SYNC_ON          3003
#define ID_SYNC_OFF         3004
#define ID_START_TIMER      3005
#define ID_STOP_TIMER       3006
#define ID_LISTBOX          4001

// Глобальные переменные для окон
HINSTANCE hInst;
HWND hMainWnd;
HWND hListBox;

// Объекты синхронизации и контроля потоков
CRITICAL_SECTION g_CriticalSection; // Сама критическая секция Win32
bool g_IsSyncEnabled = false;       // Флаг: включено ли согласование
bool g_ThreadsRunning = false;      // Флаг: крутятся ли потоки бегущей строки
HANDLE g_hThread1 = NULL;           // Хэндл первого потока
HANDLE g_hThread2 = NULL;           // Хэндл второго потока

// Переменные для ожидающего таймера
HANDLE g_hWaitableTimer = NULL;     // Хэндл таймера ядра
HANDLE g_hTimerWatcherThread = NULL;// Поток, который ждет срабатывания таймера
bool g_TimerRunning = false;        // Флаг работы таймера
int g_TimerAbrasionCount = 0;       // Лабораторный счетчик тиков
bool g_IsTimeoutTriggered = false; // Флаг: закрылось ли окно по таймауту

// Текст бегущей строки по заданию
const char* g_BaseText = "Bitiukova 50322";

// Функция для безопасного добавления логов в ListBox из любого потока
void LogToUI(const char* format, ...) {
    char buffer[512];
    va_list args;
    va_start(args, format);
    vsprintf_s(buffer, format, args);
    va_end(args);

    // Добавляем строчку в конец ListBox
    int index = SendMessageA(hListBox, LB_ADDSTRING, 0, (LPARAM)buffer);
    // Скроллим список вниз, чтобы видеть свежие логи
    SendMessageA(hListBox, LB_SETTOPINDEX, index, 0);
}

// Функция работы фонового потока (Логика Бегущей строки - K16)
DWORD WINAPI WorkerThreadLogics(LPVOID lpParam) {
    int threadNum = (int)(INT_PTR)lpParam;
    int stringLength = (int)strlen(g_BaseText);
    // Формула по варианту K16: N = 4 * длина строки
    int totalStepsForAtomicRun = 4 * stringLength;

    while (g_ThreadsRunning) {
        if (g_IsSyncEnabled) {
            // Вход. Ключ который может быть только у одного потока, обеспечивает работу только одного потока в данный момент времени
            EnterCriticalSection(&g_CriticalSection);
        }

        LogToUI("Thread #%d: STARTED atomic output cycle (%d steps).", threadNum, totalStepsForAtomicRun);

        // Крутим цикл анимации сдвига букв ровно N раз
        for (int step = 1; step <= totalStepsForAtomicRun; step++) {
            if (!g_ThreadsRunning) break;

            // Считаем циклический сдвиг строки
            int shift = (step - 1) % stringLength;
            std::string shiftedText = std::string(g_BaseText + shift) + std::string(g_BaseText, shift);

            LogToUI("Thread #%d [Шаг %d/%d]: %s", threadNum, step, totalStepsForAtomicRun, shiftedText.c_str());

            // Скорость смены строк, чем больше число тем медленнее сменяются строки
            Sleep(80);
        }

        LogToUI("Thread #%d: FINISHED atomic output cycle.", threadNum);

        if (g_IsSyncEnabled) {
            // Освобождаем критическую секцию для других потоков. Ключ который может быть только у одного потока
            LeaveCriticalSection(&g_CriticalSection);
        }

        // Пауза между циклами, чтобы дать шанс поработать второму потоку
        Sleep(200);
    }
    return 0;
}

// Фоновый поток, караулящий системный таймер (Задание 2 - T3)
DWORD WINAPI WaitableTimerWatcher(LPVOID lpParam) {
    while (g_TimerRunning && g_hWaitableTimer != NULL) {
        // Ждем 15 секунд (или сколько настроено в SetWaitableTimer)
        DWORD result = WaitForSingleObject(g_hWaitableTimer, INFINITE);

        if (result == WAIT_OBJECT_0 && g_TimerRunning) {
            g_TimerAbrasionCount++;

            // Собираем текст по заданию: "Вызов номер X. Продолжить – RETRY. Завершить работу - ABORT"
            char msgText[256];
            sprintf_s(msgText, "Call #%d\nContinue - RETRY\nExit application - ABORT", g_TimerAbrasionCount);

            // Пишем инфу в лог на главном окне
            SYSTEMTIME st;
            GetLocalTime(&st);
            LogToUI("[%02d:%02d:%02d] MessageBox #%d displayed", st.wHour, st.wMinute, st.wSecond, g_TimerAbrasionCount);

            // ХИТРЫЙ ТРЮК: Взводим обычный оконный таймер прямо перед показом MessageBox.
            // Он сработает ровно через 15 секунд (15000 мс). Если мы за это время не нажмем кнопку,
            // Windows пришлет событие закрытия окна. Идентификатор таймера сделаем, например, 999.
            SetTimer(hMainWnd, 999, 5000, NULL); // время автозакрытия окна

            // Показываем модальное окно с кнопками Повторить (RETRY) и Отмена (ABORT)
            int buttonClicked = MessageBoxA(hMainWnd, msgText, "T3 Timer Control", MB_RETRYCANCEL | MB_ICONQUESTION);

            // Как только окно закрылось (кнопкой или по таймауту) — сразу убиваем оконный таймер, чтобы он не тикал зря
            KillTimer(hMainWnd, 999);

            // Проверяем, что нажал пользователь (или что прилетело по таймауту)
            if (buttonClicked == IDRETRY) {
                // Если флаг таймаута НЕ взведен — значит, кнопку нажал человек вручную
                if (!g_IsTimeoutTriggered) {
                    // Добавили слово "пользователя" для ручного нажатия
                    LogToUI("System: User selected RETRY. Continuing execution.");
                }
                // Сбрасываем флаг в исходное состояние, чтобы подготовиться к следующему окну
                g_IsTimeoutTriggered = false;
            }
            else if (buttonClicked == IDCANCEL) {
                // В Win32 стиле MB_RETRYCANCEL кнопка "Отмена" возвращает IDCANCEL (это наш ABORT)
                LogToUI("System: ABORT selected. Shutting down...");
                Sleep(1000); // Даем секунду, чтобы студент прочитал лог

                // Полностью закрываем приложение, как требует методичка
                PostQuitMessage(0);
                break;
            }
        }
    }
    return 0;
}

// Функция для динамического создания меню вверху окна
void CreateMainMenu(HWND hWnd) {
    HMENU hMenu = CreateMenu();
    HMENU hSubMenuManage = CreatePopupMenu();
    HMENU hSubMenuTimer = CreatePopupMenu();

    // Забиваем пункты управления потоками
    AppendMenuA(hSubMenuManage, MF_STRING, ID_START_THREADS, "Start Threads");
    AppendMenuA(hSubMenuManage, MF_STRING, ID_STOP_THREADS, "Stop Threads");
    AppendMenuA(hMenu, MF_POPUP, (UINT_PTR)hSubMenuManage, "Threads");

    // Забиваем пункты работы с таймером
    AppendMenuA(hSubMenuTimer, MF_STRING, ID_START_TIMER, "Start T3 Timer");
    AppendMenuA(hSubMenuTimer, MF_STRING, ID_STOP_TIMER, "Stop Timer");
    AppendMenuA(hMenu, MF_POPUP, (UINT_PTR)hSubMenuTimer, "Timer");

    SetMenu(hWnd, hMenu);
}

// Показ контекстного (PopUp) меню по правому клику мыши
void ShowContextMenu(HWND hWnd, POINT pt) {
    HMENU hContextMenu = CreatePopupMenu();

    // Ставим галочки в зависимости от того, включена ли сейчас синхронизация
    UINT syncOnFlags = MF_STRING | (g_IsSyncEnabled ? MF_CHECKED : MF_UNCHECKED);
    UINT syncOffFlags = MF_STRING | (!g_IsSyncEnabled ? MF_CHECKED : MF_UNCHECKED);

    AppendMenuA(hContextMenu, syncOnFlags, ID_SYNC_ON, "Enable Synchronization");
    AppendMenuA(hContextMenu, syncOffFlags, ID_SYNC_OFF, "Disable Synchronization");

    // Отрисовываем меню ровно там, где находится курсор мыши
    TrackPopupMenu(hContextMenu, TPM_LEFTALIGN | TPM_RIGHTBUTTON, pt.x, pt.y, 0, hWnd, NULL);
    DestroyMenu(hContextMenu);
}

// Главная оконная процедура (сюда винда шлет все события и клики)
LRESULT CALLBACK WndProc(HWND hWnd, UINT message, WPARAM wParam, LPARAM lParam) {
    switch (message) {
    case WM_CREATE: {
        // Запускаем создание верхнего меню
        CreateMainMenu(hWnd);

        // Создаем встроенный список ListBox на весь экран для вывода наших логов
        hListBox = CreateWindowExA(WS_EX_CLIENTEDGE, "LISTBOX", NULL,
            WS_CHILD | WS_VISIBLE | WS_VSCROLL | LBS_NOTIFY | LBS_OWNERDRAWFIXED | LBS_HASSTRINGS,
            10, 10, 560, 420, hWnd, (HMENU)ID_LISTBOX, hInst, NULL);

        LogToUI("System: Window created. Right-click to open the synchronization menu.");
        break;
    }
    case WM_DRAWITEM: {
        LPDRAWITEMSTRUCT lpDIS = (LPDRAWITEMSTRUCT)lParam;
        if (lpDIS->CtlID == ID_LISTBOX && lpDIS->itemID != (UINT)-1) {
            char text[256];
            // Извлекаем текст текущей строчки из ListBox
            SendMessageA(lpDIS->hwndItem, LB_GETTEXT, lpDIS->itemID, (LPARAM)text);

            // По умолчанию ставим белый фон для строк
            HBRUSH hBgBrush = CreateSolidBrush(RGB(255, 255, 255));
            COLORREF textColor = RGB(0, 0, 0); // По умолчанию текст черный

            // Если строка принадлежит Потоку 1 — красим текст в КРАСНЫЙ
            if (strstr(text, "Thread #1") != NULL) {
                textColor = RGB(220, 20, 60); // Красный (Crimson)
            }
            // Если строка принадлежит Потоку 2 — красим текст в ЗЕЛЁНЫЙ
            else if (strstr(text, "Thread #2") != NULL) {
                textColor = RGB(0, 150, 0); // Зелёный (Темный для читаемости)
            }
            // Если кнопку RETRY нажал САМ ПОЛЬЗОВАТЕЛЬ — красим строчку в ЯРКО-КРАСНЫЙ
            else if (strstr(text, "users") != NULL) {
                textColor = RGB(255, 0, 0); // Чистый красный
            }
            // Если сработал АВТО-ОТВЕТ по таймауту — красим строчку в ЯРКО-ЗЕЛЁНЫЙ
            else if (strstr(text, "Auto-answer") != NULL) {
                textColor = RGB(0, 200, 0); // Яркий зелёный
            }
            // Системные логи и таймер оставим синими или черными
            else if (strstr(text, "System") != NULL || strstr(text, "timer") != NULL || strstr(text, "MessageBox") != NULL) {
                textColor = RGB(0, 0, 0); // Чёрный
            }

            // Отрисовываем фон строки
            FillRect(lpDIS->hDC, &lpDIS->rcItem, hBgBrush);
            DeleteObject(hBgBrush);

            // Если препод выделил строчку мышкой, подсветим фон синим
            if (lpDIS->itemState & ODS_SELECTED) {
                HBRUSH hSelBrush = CreateSolidBrush(GetSysColor(COLOR_HIGHLIGHT));
                FillRect(lpDIS->hDC, &lpDIS->rcItem, hSelBrush);
                DeleteObject(hSelBrush);
                textColor = RGB(255, 255, 255); // Текст выделенной строки сделаем белым
            }

            // Рисуем сам текст с выбранным цветом
            SetBkMode(lpDIS->hDC, TRANSPARENT);
            SetTextColor(lpDIS->hDC, textColor);
            DrawTextA(lpDIS->hDC, text, -1, &lpDIS->rcItem, DT_LEFT | DT_VCENTER | DT_SINGLELINE);
        }
        return TRUE;
    }
    case WM_COMMAND: {
        int wmId = LOWORD(wParam);
        switch (wmId) {
        case ID_START_THREADS: // Кликнули "Запустить потоки"
            if (!g_ThreadsRunning) {
                g_ThreadsRunning = true;
                SendMessageA(hListBox, LB_RESETCONTENT, 0, 0); // Чистим старый лог
                LogToUI("System: Starting worker threads...");

                // Создаем и пускаем два параллельных потока Win32
                g_hThread1 = CreateThread(NULL, 0, WorkerThreadLogics, (LPVOID)1, 0, NULL);
                g_hThread2 = CreateThread(NULL, 0, WorkerThreadLogics, (LPVOID)2, 0, NULL);
            }
            break;
        case ID_STOP_THREADS: // Кликнули "Остановить потоки"
            g_ThreadsRunning = false;
            LogToUI("System: Stop signal sent to worker threads.");
            break;
        case ID_SYNC_ON: // Выбрали "Включить согласование" в PopUp
            g_IsSyncEnabled = true;
            LogToUI("System: Synchronization ENABLED (Critical Section active).");
            break;
        case ID_SYNC_OFF: // Выбрали "Выключить согласование" в PopUp
            g_IsSyncEnabled = false;
            LogToUI("System: Synchronization DISABLED (Threads run independently).");
            break;
        case ID_START_TIMER: // Кликнули "Запустить таймер T3"
            if (!g_TimerRunning) {
                // Создаем неименованный таймер ядра с автосбросом
                g_hWaitableTimer = CreateWaitableTimer(NULL, FALSE, NULL);
                if (g_hWaitableTimer != NULL) {
                    g_TimerRunning = true;
                    g_TimerAbrasionCount = 0;
                    LogToUI("System: T3 timer started. Waiting for the first tick...");

                    LARGE_INTEGER li;
                    // первый запуск произойдет через 15 секунд после нажатия "Запустить таймер T3" (в единицах по 100 наносекунд)
                    li.QuadPart = -(5 * 10000000); // время старта (минус означает относительное время от текущего момента)
                    // После первого тика, того что через 15 сек, все последующие будут каждые 15 секунды (15000 мс)
                    SetWaitableTimer(g_hWaitableTimer, &li, 5000, NULL, NULL, FALSE); // время повтора

                    // Пускаем поток, который будет караулить сигналы таймера
                    g_hTimerWatcherThread = CreateThread(NULL, 0, WaitableTimerWatcher, NULL, 0, NULL);
                }
            }
            break;
        case ID_STOP_TIMER: // Кликнули "Остановить таймер"
            g_TimerRunning = false;
            if (g_hWaitableTimer != NULL) {
                CloseHandle(g_hWaitableTimer); // Закрываем хэндл в системе
                g_hWaitableTimer = NULL;
            }
            LogToUI("System: T3 timer stopped.");
            break;
        }
        break;
    }
    case WM_CONTEXTMENU: { // Событие правого клика мыши по окну
        POINT pt;
        pt.x = LOWORD(lParam);
        pt.y = HIWORD(lParam);
        // Если вызвали с клавиатуры, берем координаты центра окна
        if (pt.x == -1 && pt.y == -1) {
            RECT rect;
            GetWindowRect(hWnd, &rect);
            pt.x = rect.left + (rect.right - rect.left) / 2;
            pt.y = rect.top + (rect.bottom - rect.top) / 2;
        }
        ShowContextMenu(hWnd, pt);
        break;
    }
    case WM_TIMER: {
        if (wParam == 999) {
            HWND hMsgBox = GetLastActivePopup(hWnd);
            if (hMsgBox != hWnd) {
                // ИСПРАВЛЯЕМ ТУТ: Взводим флаг перед закрытием, чтобы поток знал, что это таймаут!
                g_IsTimeoutTriggered = true;

                LogToUI("System: No response within 5 seconds. Automatic RETRY selected.");
                EndDialog(hMsgBox, IDRETRY);
            }
        }
        break;
    }
    case WM_DESTROY:
        g_ThreadsRunning = false;
        g_TimerRunning = false;

        // Подчищаем за собой хэндлы в операционной системе, чтобы память не текла
        if (g_hWaitableTimer) CloseHandle(g_hWaitableTimer);

        // Удаляем объект критической секции из Windows
        DeleteCriticalSection(&g_CriticalSection);

        PostQuitMessage(0);
        break;
    default:
        return DefWindowProc(hWnd, message, wParam, lParam);
    }
    return 0;
}

// Главная точка входа приложения Windows (аналог main)
int WINAPI WinMain(HINSTANCE hInstance, HINSTANCE hPrevInstance, LPSTR lpCmdLine, int nCmdShow) {
    hInst = hInstance;

    // Инициализируем системную критическую секцию перед созданием графики
    InitializeCriticalSection(&g_CriticalSection);

    // Регистрируем класс нашего будущего окна в Windows
    WNDCLASSEXA wcex = { 0 };
    wcex.cbSize = sizeof(WNDCLASSEXA);
    wcex.style = CS_HREDRAW | CS_VREDRAW;
    wcex.lpfnWndProc = WndProc;
    wcex.hInstance = hInstance;
    wcex.hCursor = LoadCursor(NULL, IDC_ARROW);
    wcex.hbrBackground = (HBRUSH)(COLOR_WINDOW + 1);
    wcex.lpszClassName = "LabSyncWindowClass";

    if (!RegisterClassExA(&wcex)) {
        return FALSE;
    }

    // Физически создаем главное окно программы на экране
    hMainWnd = CreateWindowA("LabSyncWindowClass", "Thread Synchronization Laboratory  - Bitiukova D.I. гр. 50322",
        WS_OVERLAPPEDWINDOW & ~WS_THICKFRAME & ~WS_MAXIMIZEBOX, // Запрещаем менять размер окна
        CW_USEDEFAULT, CW_USEDEFAULT, 600, 500, NULL, NULL, hInstance, NULL);

    if (!hMainWnd) {
        return FALSE;
    }

    ShowWindow(hMainWnd, nCmdShow);
    UpdateWindow(hMainWnd);

    // Главный цикл обработки системных сообщений от Windows
    MSG msg;
    while (GetMessage(&msg, NULL, 0, 0)) {
        TranslateMessage(&msg);
        DispatchMessage(&msg);
    }

    return (int)msg.wParam;
}