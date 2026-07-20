#include "framework.h"
#include "resource.h"
#include <strsafe.h>

#define MAX_LOADSTRING 100

// Фамилия слушателя - подставляется в текст "бегущей строки"
#define STUDENT_SURNAME TEXT("Bitiukova")

// Индексы: 0 - первичный поток, 1 - "Поток 1", 2 - "Поток 2"
#define THREAD_COUNT 3

#define MARQUEE_Y1  150
#define MARQUEE_Y2  190
#define MARQUEE_START_X 20
#define MARQUEE_MAX_X    600

HINSTANCE hInst;
HWND      g_hMainWnd;
TCHAR szTitle[MAX_LOADSTRING];
TCHAR szWindowClass[MAX_LOADSTRING];

// Данные о потоках (п.3 задания)
HANDLE          hSecThread[THREAD_COUNT]    = { 0 };  // дескрипторы потоков
DWORD           dwSecThreadId[THREAD_COUNT] = { 0 };  // идентификаторы потоков
volatile BOOL   g_bThreadActive[THREAD_COUNT] = { 0 }; // существует ли поток (для проверки перед созданием)
volatile BOOL   g_bStopThread[THREAD_COUNT]   = { 0 }; // сигнал кооперативной остановки
volatile int    g_nMarqueeX[THREAD_COUNT]     = { 0 }; // текущая позиция "бегущей строки"
UINT            g_uThCount = 0;                        // счётчик созданных вторичных потоков

// Прототипы
ATOM                MyRegisterClass(HINSTANCE hInstance);
BOOL                InitInstance(HINSTANCE, int);
LRESULT CALLBACK    WndProc(HWND, UINT, WPARAM, LPARAM);
INT_PTR CALLBACK    About(HWND, UINT, WPARAM, LPARAM);
INT_PTR CALLBACK    ThreadInfoDlgProc(HWND, UINT, WPARAM, LPARAM);
DWORD WINAPI        SecondaryThreadProc(LPVOID lpParam);

void CreateSecondaryThread(HWND hwnd, int idx, BOOL bSuspended);
void SuspendSecondaryThread(HWND hwnd, int idx);
void ResumeSecondaryThread(HWND hwnd, int idx);
void TerminateSecondaryThread(HWND hwnd, int idx);
void ChangeThreadPriority(HWND hwnd, int idx, BOOL bIncrease);
void ShowThreadInfo(HWND hwnd, int idx);


int APIENTRY _tWinMain(_In_ HINSTANCE hInstance,
                     _In_opt_ HINSTANCE hPrevInstance,
                     _In_ LPTSTR    lpCmdLine,
                     _In_ int       nCmdShow)
{
    UNREFERENCED_PARAMETER(hPrevInstance);
    UNREFERENCED_PARAMETER(lpCmdLine);

    LoadString(hInstance, IDS_APP_TITLE, szTitle, MAX_LOADSTRING);
    LoadString(hInstance, IDC_THREAD_LB, szWindowClass, MAX_LOADSTRING);
    MyRegisterClass(hInstance);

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
    wcex.hIcon = LoadIcon(hInstance, MAKEINTRESOURCE(IDI_THREAD_LB));
    wcex.hCursor = LoadCursor(nullptr, IDC_ARROW);
    wcex.hbrBackground = (HBRUSH)(COLOR_WINDOW + 1);
    wcex.lpszMenuName = MAKEINTRESOURCE(IDC_THREAD_LB);
    wcex.lpszClassName = szWindowClass;
    wcex.hIconSm = LoadIcon(wcex.hInstance, MAKEINTRESOURCE(IDI_SMALL));

    return RegisterClassEx(&wcex);
}

BOOL InitInstance(HINSTANCE hInstance, int nCmdShow)
{
    hInst = hInstance;

    HWND hWnd = CreateWindowEx(0, szWindowClass, szTitle, WS_OVERLAPPEDWINDOW,
        CW_USEDEFAULT, 0, 700, 400, nullptr, nullptr, hInstance, nullptr);

    if (!hWnd)
    {
        return FALSE;
    }

    g_hMainWnd = hWnd;

    // Индекс 0 - первичный поток (данные о нём известны сразу)
    hSecThread[0] = GetCurrentThread();      // псевдодескриптор
    dwSecThreadId[0] = GetCurrentThreadId();
    g_bThreadActive[0] = TRUE;

    ShowWindow(hWnd, nCmdShow);
    UpdateWindow(hWnd);

    return TRUE;
}

// SecondaryThreadProc - функция вторичного потока (п.3.1). В бесконечном цикле "бежит" строка "Вторичный поток создал <Фамилия>" по главному окну,
// пока не будет установлен флаг g_bStopThread[idx] (кооперативная остановка) или поток не будет физически приостановлен через SuspendThread.
DWORD WINAPI SecondaryThreadProc(LPVOID lpParam)
{
    int idx = (int)(INT_PTR)lpParam;

    TCHAR szText[64];
    StringCchPrintf(szText, 64, TEXT("Secondary thread created by %s"), STUDENT_SURNAME);

    int x = MARQUEE_START_X;
    g_nMarqueeX[idx] = x;

    while (!g_bStopThread[idx])
    {
        x += 3;
        if (x > MARQUEE_MAX_X) x = MARQUEE_START_X;
        g_nMarqueeX[idx] = x;

        RECT rc;
        GetClientRect(g_hMainWnd, &rc);
        rc.top = (idx == 1) ? (MARQUEE_Y1 - 20) : (MARQUEE_Y2 - 20);
        rc.bottom = (idx == 1) ? (MARQUEE_Y1 + 5) : (MARQUEE_Y2 + 5);
        InvalidateRect(g_hMainWnd, &rc, TRUE);

        Sleep(60);
    }

    return 0;
}

// п.3.1 / 3.2 - создание вторичного потока (обычного или "ждущего")
void CreateSecondaryThread(HWND hwnd, int idx, BOOL bSuspended)
{
    if (g_bThreadActive[idx])
    {
        MessageBox(hwnd, TEXT("This thread has already been created. Please terminate it first."),
            TEXT("Information"), MB_OK | MB_ICONWARNING);
        return;
    }

    g_bStopThread[idx] = FALSE;
    g_nMarqueeX[idx] = MARQUEE_START_X;

    DWORD dwFlags = bSuspended ? CREATE_SUSPENDED : 0;
    HANDLE h = CreateThread(NULL, 0, SecondaryThreadProc,
        (LPVOID)(INT_PTR)idx, dwFlags, &dwSecThreadId[idx]);

    if (!h)
    {
        TCHAR msg[128];
        StringCchPrintf(msg, 128, TEXT("Failed to create thread. Error code: %lu"), GetLastError());
        MessageBox(hwnd, msg, TEXT("Error"), MB_OK | MB_ICONERROR);
        return;
    }

    hSecThread[idx] = h;
    g_bThreadActive[idx] = TRUE;
    g_uThCount++;
}

// п.3.3 - приостановить поток
void SuspendSecondaryThread(HWND hwnd, int idx)
{
    if (!g_bThreadActive[idx])
    {
        MessageBox(hwnd, TEXT("Thread has not been created."), TEXT("Information"), MB_OK | MB_ICONWARNING);
        return;
    }

    if (SuspendThread(hSecThread[idx]) == (DWORD)-1)
    {
        TCHAR msg[128];
        StringCchPrintf(msg, 128, TEXT("SuspendThread failed. Error code: %lu"), GetLastError());
        MessageBox(hwnd, msg, TEXT("Error"), MB_OK | MB_ICONERROR);
    }
}

// п.3.4 - продолжить работу потока
void ResumeSecondaryThread(HWND hwnd, int idx)
{
    if (!g_bThreadActive[idx])
    {
        MessageBox(hwnd, TEXT("Thread has not been created."), TEXT("Information"), MB_OK | MB_ICONWARNING);
        return;
    }

    if (ResumeThread(hSecThread[idx]) == (DWORD)-1)
    {
        TCHAR msg[128];
        StringCchPrintf(msg, 128, TEXT("ResumeThread failed. Error code: %lu"), GetLastError());
        MessageBox(hwnd, msg, TEXT("Error"), MB_OK | MB_ICONERROR);
    }
}

// п.3.5 - уничтожить поток. Сначала пробуем кооперативно (флаг остановки + пробуждение, если поток был приостановлен), и только если поток не
// отреагировал за отведённое время - принудительно через TerminateThread. TerminateThread не рекомендуется к прямому использованию (не вызывает
// деструкторов, не освобождает ресурсы потока - см. лит. [2],[3] задания), поэтому используется как запасной вариант.
void TerminateSecondaryThread(HWND hwnd, int idx)
{
    if (!g_bThreadActive[idx])
    {
        MessageBox(hwnd, TEXT("Thread has not been created."), TEXT("Information"), MB_OK | MB_ICONWARNING);
        return;
    }

    g_bStopThread[idx] = TRUE;
    ResumeThread(hSecThread[idx]); // разбудить, если был приостановлен - иначе флаг не будет замечен

    if (WaitForSingleObject(hSecThread[idx], 500) == WAIT_TIMEOUT)
    {
        TerminateThread(hSecThread[idx], (DWORD)(100 + idx));
    }

    g_bThreadActive[idx] = FALSE;

    RECT rc;
    GetClientRect(hwnd, &rc);
    InvalidateRect(hwnd, &rc, TRUE);
}

// п.3.6 / 3.7 - изменение относительного приоритета потока
void ChangeThreadPriority(HWND hwnd, int idx, BOOL bIncrease)
{
    if (!g_bThreadActive[idx])
    {
        MessageBox(hwnd, TEXT("Thread has not been created."), TEXT("Information"), MB_OK | MB_ICONWARNING);
        return;
    }

    static const int ladder[] = {
        THREAD_PRIORITY_IDLE, THREAD_PRIORITY_LOWEST, THREAD_PRIORITY_BELOW_NORMAL,
        THREAD_PRIORITY_NORMAL, THREAD_PRIORITY_ABOVE_NORMAL, THREAD_PRIORITY_HIGHEST,
        THREAD_PRIORITY_TIME_CRITICAL
    };
    const int n = sizeof(ladder) / sizeof(ladder[0]);

    int cur = GetThreadPriority(hSecThread[idx]);
    if (cur == THREAD_PRIORITY_ERROR_RETURN)
    {
        MessageBox(hwnd, TEXT("Failed to get current thread priority."), TEXT("Error"), MB_OK | MB_ICONERROR);
        return;
    }

    int pos = 3; // NORMAL по умолчанию, если текущее значение не найдено в лестнице
    for (int i = 0; i < n; i++)
        if (ladder[i] == cur) { pos = i; break; }

    if (bIncrease && pos < n - 1) pos++;
    else if (!bIncrease && pos > 0) pos--;

    SetThreadPriority(hSecThread[idx], ladder[pos]);
}

// Вспомогательные функции для диалога информации о потоке
static LPCTSTR ThreadPriorityName(int p)
{
    switch (p)
    {
    case THREAD_PRIORITY_IDLE:          return TEXT("Idle");
    case THREAD_PRIORITY_LOWEST:        return TEXT("Lowest");
    case THREAD_PRIORITY_BELOW_NORMAL:  return TEXT("Below normal");
    case THREAD_PRIORITY_NORMAL:        return TEXT("Normal");
    case THREAD_PRIORITY_ABOVE_NORMAL:  return TEXT("Above normal");
    case THREAD_PRIORITY_HIGHEST:       return TEXT("Highest");
    case THREAD_PRIORITY_TIME_CRITICAL: return TEXT("Time critical");
    default:                            return TEXT("Unknown");
    }
}

static double FileTimeToSeconds(const FILETIME& ft)
{
    ULARGE_INTEGER u;
    u.LowPart = ft.dwLowDateTime;
    u.HighPart = ft.dwHighDateTime;
    return (double)u.QuadPart / 10000000.0;
}

// п.3.8 - диалог "Информация о потоке". idx: 0 - первичный, 1/2 - вторичные.
void ShowThreadInfo(HWND hwnd, int idx)
{
    DialogBoxParam(hInst, MAKEINTRESOURCE(IDD_THREADINFO), hwnd, ThreadInfoDlgProc, (LPARAM)idx);
}

INT_PTR CALLBACK ThreadInfoDlgProc(HWND hDlg, UINT message, WPARAM wParam, LPARAM lParam)
{
    switch (message)
    {
    case WM_INITDIALOG:
    {
        int idx = (int)lParam;
        HWND hList = GetDlgItem(hDlg, IDC_LIST_THREADINFO);
        TCHAR buf[160];

        if (!hSecThread[idx])
        {
            SendMessage(hList, LB_ADDSTRING, 0, (LPARAM)TEXT("Thread has not been created."));
            return (INT_PTR)TRUE;
        }

        // 3.8.1 Идентификатор потока
        StringCchPrintf(buf, 160, TEXT("Thread ID (TID): %lu"), dwSecThreadId[idx]);
        SendMessage(hList, LB_ADDSTRING, 0, (LPARAM)buf);

        // 3.8.2 Дескриптор потока
        StringCchPrintf(buf, 160, TEXT("Thread Handle: 0x%p"), hSecThread[idx]);
        SendMessage(hList, LB_ADDSTRING, 0, (LPARAM)buf);

        // 3.8.3 Состояние потока
        DWORD exitCode;
        if (!GetExitCodeThread(hSecThread[idx], &exitCode))
        {
            StringCchPrintf(buf, 160, TEXT("State: GetExitCodeThread failed (%lu)"), GetLastError());
        }
        else if (exitCode != STILL_ACTIVE)
        {
            StringCchPrintf(buf, 160, TEXT("State: terminated, exit code = %lu"), exitCode);
        }
        else if (idx == 0)
        {
            StringCchCopy(buf, 160, TEXT("State: running (primary thread)"));
        }
        else
        {
            // "Подглядываем" состояние приостановки: SuspendThread возвращает предыдущий счётчик приостановки, затем сразу возвращаем как было.
            DWORD sc = SuspendThread(hSecThread[idx]);
            if (sc != (DWORD)-1)
            {
                ResumeThread(hSecThread[idx]);
                StringCchCopy(buf, 160, sc > 0 ? TEXT("State: suspended") : TEXT("State: running"));
            }
            else
            {
                StringCchCopy(buf, 160, TEXT("State: running (suspend state unavailable)"));
            }
        }
        SendMessage(hList, LB_ADDSTRING, 0, (LPARAM)buf);

        // 3.8.4 Относительный приоритет
        int prio = GetThreadPriority(hSecThread[idx]);
        if (prio == THREAD_PRIORITY_ERROR_RETURN)
            StringCchPrintf(buf, 160, TEXT("Priority: GetThreadPriority failed (%lu)"), GetLastError());
        else
            StringCchPrintf(buf, 160, TEXT("Priority: %s (%d)"), ThreadPriorityName(prio), prio);
        SendMessage(hList, LB_ADDSTRING, 0, (LPARAM)buf);

        // 3.8.5 Время работы потока с момента его создания
        FILETIME ftCreate, ftExit, ftKernel, ftUser;
        if (GetThreadTimes(hSecThread[idx], &ftCreate, &ftExit, &ftKernel, &ftUser))
        {
            FILETIME ftNow;
            GetSystemTimeAsFileTime(&ftNow);

            ULARGE_INTEGER uCreate, uNow;
            uCreate.LowPart = ftCreate.dwLowDateTime;  uCreate.HighPart = ftCreate.dwHighDateTime;
            uNow.LowPart = ftNow.dwLowDateTime;        uNow.HighPart = ftNow.dwHighDateTime;

            double lifetime = (double)(uNow.QuadPart - uCreate.QuadPart) / 10000000.0;
            StringCchPrintf(buf, 160, TEXT("Running time: %.2f sec"), lifetime);
            SendMessage(hList, LB_ADDSTRING, 0, (LPARAM)buf);

            StringCchPrintf(buf, 160, TEXT("User: %.2f sec, Kernel: %.2f sec"),
                FileTimeToSeconds(ftUser), FileTimeToSeconds(ftKernel));
            SendMessage(hList, LB_ADDSTRING, 0, (LPARAM)buf);
        }
        else
        {
            StringCchPrintf(buf, 160, TEXT("Running time: GetThreadTimes failed (%lu)"), GetLastError());
            SendMessage(hList, LB_ADDSTRING, 0, (LPARAM)buf);
        }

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

        // Поток 1
        case IDM_T1_CREATE:           CreateSecondaryThread(hWnd, 1, FALSE); break;
        case IDM_T1_CREATE_SUSPENDED: CreateSecondaryThread(hWnd, 1, TRUE);  break;
        case IDM_T1_SUSPEND:          SuspendSecondaryThread(hWnd, 1);      break;
        case IDM_T1_RESUME:           ResumeSecondaryThread(hWnd, 1);       break;
        case IDM_T1_TERMINATE:        TerminateSecondaryThread(hWnd, 1);    break;
        case IDM_T1_PRIO_UP:          ChangeThreadPriority(hWnd, 1, TRUE);  break;
        case IDM_T1_PRIO_DOWN:        ChangeThreadPriority(hWnd, 1, FALSE); break;

        // Поток 2
        case IDM_T2_CREATE:           CreateSecondaryThread(hWnd, 2, FALSE); break;
        case IDM_T2_CREATE_SUSPENDED: CreateSecondaryThread(hWnd, 2, TRUE);  break;
        case IDM_T2_SUSPEND:          SuspendSecondaryThread(hWnd, 2);      break;
        case IDM_T2_RESUME:           ResumeSecondaryThread(hWnd, 2);       break;
        case IDM_T2_TERMINATE:        TerminateSecondaryThread(hWnd, 2);    break;
        case IDM_T2_PRIO_UP:          ChangeThreadPriority(hWnd, 2, TRUE);  break;
        case IDM_T2_PRIO_DOWN:        ChangeThreadPriority(hWnd, 2, FALSE); break;

        // Информация о потоках
        case IDM_INFO_PRIMARY: ShowThreadInfo(hWnd, 0); break;
        case IDM_INFO_T1:      ShowThreadInfo(hWnd, 1); break;
        case IDM_INFO_T2:      ShowThreadInfo(hWnd, 2); break;

        default:
            return DefWindowProc(hWnd, message, wParam, lParam);
        }
    }
    break;

    case WM_PAINT:
    {
        PAINTSTRUCT ps;
        HDC hdc = BeginPaint(hWnd, &ps);

        TCHAR szText[64];
        StringCchPrintf(szText, 64, TEXT("Secondary thread created by %s"), STUDENT_SURNAME);
        int len = lstrlen(szText);

        SetBkMode(hdc, TRANSPARENT);

        if (g_bThreadActive[1])
        {
            SetTextColor(hdc, RGB(0, 0, 200));
            TextOut(hdc, g_nMarqueeX[1], MARQUEE_Y1, szText, len);
        }
        if (g_bThreadActive[2])
        {
            SetTextColor(hdc, RGB(200, 0, 0));
            TextOut(hdc, g_nMarqueeX[2], MARQUEE_Y2, szText, len);
        }

        EndPaint(hWnd, &ps);
    }
    break;

    case WM_DESTROY:
    {
        // Корректно останавливаем вторичные потоки перед закрытием приложения
        for (int i = 1; i <= 2; i++)
        {
            if (g_bThreadActive[i] && hSecThread[i])
            {
                g_bStopThread[i] = TRUE;
                ResumeThread(hSecThread[i]);
                if (WaitForSingleObject(hSecThread[i], 500) == WAIT_TIMEOUT)
                    TerminateThread(hSecThread[i], 0);
                CloseHandle(hSecThread[i]);
            }
        }
        PostQuitMessage(0);
    }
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
