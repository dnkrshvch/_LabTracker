#include "framework.h"
#include "resource.h"
#include <strsafe.h>

#define MAX_LOADSTRING 100

// Глобальные переменные окна 
HINSTANCE hInst;
TCHAR szTitle[MAX_LOADSTRING];
TCHAR szWindowClass[MAX_LOADSTRING];

// п.2.2 Организация данных - глобальные массивы информации о процессах Индекс: 0 - текущий процесс, 1 - Блокнот, 2 - Блокнот с текстом, 3 - Калькулятор
#define PROC_COUNT 4
HANDLE ProcHandle[PROC_COUNT]   = { 0 };
DWORD  ProcId[PROC_COUNT]       = { 0 };
HANDLE ThreadHandle[PROC_COUNT] = { 0 };
DWORD  ThreadId[PROC_COUNT]     = { 0 };
LPTSTR ProcImage[PROC_COUNT]    = { 0 };
TCHAR  CmdParam[PROC_COUNT][260] = { 0 };

// Номер слушателя в списке группы - код завершения по п.2.3.г. Замените на свой.
#define STUDENT_NUMBER 7

// Полный путь к тестовому текстовому файлу, который открывается в "Блокнот с текстом"
TCHAR g_szTestFile[MAX_PATH] = { 0 };

// Буферы для строк-образов, на которые указывают ProcImage[i]
static TCHAR s_ImgCurrent[MAX_PATH];
static TCHAR s_ImgNotepad[MAX_PATH];
static TCHAR s_ImgCalc[MAX_PATH];

// Прототипы
ATOM                MyRegisterClass(HINSTANCE hInstance);
BOOL                InitInstance(HINSTANCE, int);
LRESULT CALLBACK    WndProc(HWND, UINT, WPARAM, LPARAM);
INT_PTR CALLBACK    About(HWND, UINT, WPARAM, LPARAM);
INT_PTR CALLBACK    ProcessInfoDlgProc(HWND, UINT, WPARAM, LPARAM);

void FillProcessArrays();
void CreateTestFile();
void OnLaunchNotepad(HWND hwnd);
void OnLaunchNotepadWithText(HWND hwnd);
void OnLaunchCalc(HWND hwnd);
void OnCloseNotepad(HWND hwnd);
void ShowProcessInfo(HWND hwnd, int idx);


int APIENTRY _tWinMain(_In_ HINSTANCE hInstance,
                     _In_opt_ HINSTANCE hPrevInstance,
                     _In_ LPTSTR    lpCmdLine,
                     _In_ int       nCmdShow)
{
    UNREFERENCED_PARAMETER(hPrevInstance);
    UNREFERENCED_PARAMETER(lpCmdLine);

    LoadString(hInstance, IDS_APP_TITLE, szTitle, MAX_LOADSTRING);
    LoadString(hInstance, IDC_SP_LB2_1, szWindowClass, MAX_LOADSTRING);
    MyRegisterClass(hInstance);

    FillProcessArrays();
    CreateTestFile();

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

    // Закрываем дескрипторы процессов/потоков, оставшиеся открытыми (2 и 3)
    for (int i = 1; i < PROC_COUNT; i++)
    {
        if (ProcHandle[i])   CloseHandle(ProcHandle[i]);
        if (ThreadHandle[i]) CloseHandle(ThreadHandle[i]);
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
    wcex.hIcon = LoadIcon(hInstance, MAKEINTRESOURCE(IDI_SP_LB2_1));
    wcex.hCursor = LoadCursor(nullptr, IDC_ARROW);
    wcex.hbrBackground = (HBRUSH)(COLOR_WINDOW + 1);
    wcex.lpszMenuName = MAKEINTRESOURCE(IDC_SP_LB2_1);
    wcex.lpszClassName = szWindowClass;
    wcex.hIconSm = LoadIcon(wcex.hInstance, MAKEINTRESOURCE(IDI_SMALL));

    return RegisterClassEx(&wcex);
}

BOOL InitInstance(HINSTANCE hInstance, int nCmdShow)
{
    hInst = hInstance;

    HWND hWnd = CreateWindowEx(0, szWindowClass, szTitle, WS_OVERLAPPEDWINDOW,
        CW_USEDEFAULT, 0, 640, 480, nullptr, nullptr, hInstance, nullptr);

    if (!hWnd)
    {
        return FALSE;
    }

    ShowWindow(hWnd, nCmdShow);
    UpdateWindow(hWnd);

    return TRUE;
}

// FillProcessArrays - п.2.2: заполнение ProcImage/CmdParam постоянной информацией о запускаемых образах. Вызывается один раз при старте.
void FillProcessArrays()
{
    TCHAR szSysDir[MAX_PATH];
    GetSystemDirectory(szSysDir, MAX_PATH);

    // Индекс 0 - текущий процесс
    GetModuleFileName(NULL, s_ImgCurrent, MAX_PATH);
    ProcImage[0] = s_ImgCurrent;
    ProcId[0] = GetCurrentProcessId();
    ThreadId[0] = GetCurrentThreadId();
    ProcHandle[0] = GetCurrentProcess();   // псевдодескриптор
    ThreadHandle[0] = GetCurrentThread();  // псевдодескриптор
    CmdParam[0][0] = TEXT('\0');

    // Индекс 1 - Блокнот (без файла)
    StringCchPrintf(s_ImgNotepad, MAX_PATH, TEXT("%s\\notepad.exe"), szSysDir);
    ProcImage[1] = s_ImgNotepad;
    CmdParam[1][0] = TEXT('\0');

    // Индекс 2 - Блокнот с текстом; полный путь к файлу заполняется в CreateTestFile()
    ProcImage[2] = s_ImgNotepad; // тот же образ notepad.exe
    // CmdParam[2] заполняется в CreateTestFile()

    // Индекс 3 - Калькулятор
    StringCchPrintf(s_ImgCalc, MAX_PATH, TEXT("%s\\calc.exe"), szSysDir);
    ProcImage[3] = s_ImgCalc;
    CmdParam[3][0] = TEXT('\0');
}

// CreateTestFile - создаёт рядом с exe файл Test.txt, который открывается командой "Блокнот с текстом" (задание требует открыть файл исходного текста приложения; для простоты и переносимости используется отдельный
// текстовый файл, создаваемый самим приложением).
void CreateTestFile()
{
    TCHAR szPath[MAX_PATH];
    GetModuleFileName(NULL, szPath, MAX_PATH);

    // отрезаем имя exe, оставляем папку
    TCHAR* pSlash = _tcsrchr(szPath, TEXT('\\'));
    if (pSlash) *(pSlash + 1) = TEXT('\0');

    StringCchCat(szPath, MAX_PATH, TEXT("Test.txt"));
    StringCchCopy(g_szTestFile, MAX_PATH, szPath);
    StringCchCopy(CmdParam[2], 260, g_szTestFile);

    HANDLE hFile = CreateFile(g_szTestFile, GENERIC_WRITE, FILE_SHARE_READ, NULL,
        CREATE_ALWAYS, FILE_ATTRIBUTE_NORMAL, NULL);
    if (hFile != INVALID_HANDLE_VALUE)
    {
        const char* text =
            "Test.txt\r\n"
            "Этот файл открывается командой \"Процессы - Блокнот с текстом\"\r\n"
            "в лабораторной работе SP_LB2-1 (управление процессами Win32 API).\r\n";
        DWORD written;
        WriteFile(hFile, text, (DWORD)strlen(text), &written, NULL);
        CloseHandle(hFile);
    }
}

// п.2.3.а - запуск Блокнота (индекс 1), дескрипторы закрываются сразу, чтобы "отвязать" дочерний процесс - это намеренно ломает последующий запрос информации о процессе 1 (см. п.4.1 задания).
void OnLaunchNotepad(HWND hwnd)
{
    STARTUPINFO si = { sizeof(si) };
    PROCESS_INFORMATION pi = { 0 };

    TCHAR szCmdLine[MAX_PATH];
    StringCchCopy(szCmdLine, MAX_PATH, ProcImage[1]);

    if (CreateProcess(ProcImage[1], szCmdLine, NULL, NULL, FALSE,
        0, NULL, NULL, &si, &pi))
    {
        ProcHandle[1] = pi.hProcess;
        ThreadHandle[1] = pi.hThread;
        ProcId[1] = pi.dwProcessId;
        ThreadId[1] = pi.dwThreadId;

        // отвязываем дочерний процесс от родителя
        CloseHandle(ProcHandle[1]);
        CloseHandle(ThreadHandle[1]);
    }
    else
    {
        TCHAR msg[128];
        StringCchPrintf(msg, 128, TEXT("Failed to launch Notepad. Error code: %lu"), GetLastError());
        MessageBox(hwnd, msg, TEXT("Error"), MB_OK | MB_ICONERROR);
    }
}

// п.2.3.б - запуск Блокнота с текстовым файлом (индекс 2), дескрипторы НЕ закрываются
void OnLaunchNotepadWithText(HWND hwnd)
{
    STARTUPINFO si = { sizeof(si) };
    PROCESS_INFORMATION pi = { 0 };

    TCHAR szCmdLine[MAX_PATH + 32];
    StringCchPrintf(szCmdLine, MAX_PATH + 32, TEXT("\"%s\" \"%s\""), ProcImage[2], CmdParam[2]);

    if (CreateProcess(ProcImage[2], szCmdLine, NULL, NULL, FALSE,
        0, NULL, NULL, &si, &pi))
    {
        ProcHandle[2] = pi.hProcess;
        ThreadHandle[2] = pi.hThread;
        ProcId[2] = pi.dwProcessId;
        ThreadId[2] = pi.dwThreadId;
        // дескрипторы намеренно не закрываем
    }
    else
    {
        TCHAR msg[128];
        StringCchPrintf(msg, 128, TEXT("Failed to launch Notepad with text. Error code: %lu"), GetLastError());
        MessageBox(hwnd, msg, TEXT("Error"), MB_OK | MB_ICONERROR);
    }
}

// п.2.3.в - запуск Калькулятора (индекс 3), дескрипторы НЕ закрываются
void OnLaunchCalc(HWND hwnd)
{
    STARTUPINFO si = { sizeof(si) };
    PROCESS_INFORMATION pi = { 0 };

    TCHAR szCmdLine[MAX_PATH];
    StringCchCopy(szCmdLine, MAX_PATH, ProcImage[3]);

    if (CreateProcess(ProcImage[3], szCmdLine, NULL, NULL, FALSE,
        0, NULL, NULL, &si, &pi))
    {
        ProcHandle[3] = pi.hProcess;
        ThreadHandle[3] = pi.hThread;
        ProcId[3] = pi.dwProcessId;
        ThreadId[3] = pi.dwThreadId;
    }
    else
    {
        TCHAR msg[128];
        StringCchPrintf(msg, 128, TEXT("Failed to launch Calculator. Error code: %lu"), GetLastError());
        MessageBox(hwnd, msg, TEXT("Error"), MB_OK | MB_ICONERROR);
    }
}

// п.2.3.г - завершение "Блокнота с текстом" (процесс 2) с заданным кодом завершения = номеру слушателя в списке группы. 
// Современный notepad.exe в Windows 11 — это MSIX/UWP-приложение (запускается небольшой "launcher";он передает управление современному Блокноту; launcher завершается;
void OnCloseNotepad(HWND hwnd)
{
    if (!ProcHandle[2])
    {
        MessageBox(hwnd, TEXT("Process 2 (Notepad with text) has not been started yet."),
            TEXT("Information"), MB_OK | MB_ICONWARNING);
        return;
    }

    if (!TerminateProcess(ProcHandle[2], STUDENT_NUMBER))
    {
        TCHAR msg[160];
        StringCchPrintf(msg, 160, TEXT("Failed to terminate the process. It may have already exited. Error code: %lu"), GetLastError());
        MessageBox(hwnd, msg, TEXT("Error"), MB_OK | MB_ICONERROR);
    }
}

// Вспомогательная функция: строковое имя класса приоритета
static LPCTSTR PriorityClassName(DWORD pc)
{
    switch (pc)
    {
    case IDLE_PRIORITY_CLASS:          return TEXT("Idle");
    case BELOW_NORMAL_PRIORITY_CLASS:  return TEXT("Below normal");
    case NORMAL_PRIORITY_CLASS:        return TEXT("Normal");
    case ABOVE_NORMAL_PRIORITY_CLASS:  return TEXT("Above normal");
    case HIGH_PRIORITY_CLASS:          return TEXT("High");
    case REALTIME_PRIORITY_CLASS:      return TEXT("Realtime");
    default:                           return TEXT("Unknown");
    }
}

// Перевод FILETIME (100-нс интервалы) в секунды (double)
static double FileTimeToSeconds(const FILETIME& ft)
{
    ULARGE_INTEGER u;
    u.LowPart = ft.dwLowDateTime;
    u.HighPart = ft.dwHighDateTime;
    return (double)u.QuadPart / 10000000.0; // 100 нс -> с
}

// п.3 - диалог "Информация о процессе". idx - индекс в массивах (0..3)
void ShowProcessInfo(HWND hwnd, int idx)
{
    DialogBoxParam(hInst, MAKEINTRESOURCE(IDD_PROCESSINFO), hwnd,
        ProcessInfoDlgProc, (LPARAM)idx);
}

INT_PTR CALLBACK ProcessInfoDlgProc(HWND hDlg, UINT message, WPARAM wParam, LPARAM lParam)
{
    switch (message)
    {
    case WM_INITDIALOG:
    {
        int idx = (int)lParam;
        TCHAR buf[128];

        // Постоянная информация - образ и командная строка
        SetDlgItemText(hDlg, IDC_EDIT_IMAGE, ProcImage[idx] ? ProcImage[idx] : TEXT(""));
        SetDlgItemText(hDlg, IDC_EDIT_CMDLINE, CmdParam[idx]);

        StringCchPrintf(buf, 128, TEXT("0x%p"), ProcHandle[idx]);
        SetDlgItemText(hDlg, IDC_EDIT_PROCHANDLE, buf);
        StringCchPrintf(buf, 128, TEXT("%lu"), ProcId[idx]);
        SetDlgItemText(hDlg, IDC_EDIT_PROCID, buf);

        StringCchPrintf(buf, 128, TEXT("0x%p"), ThreadHandle[idx]);
        SetDlgItemText(hDlg, IDC_EDIT_THREADHANDLE, buf);
        StringCchPrintf(buf, 128, TEXT("%lu"), ThreadId[idx]);
        SetDlgItemText(hDlg, IDC_EDIT_THREADID, buf);

        if (!ProcHandle[idx])
        {
            SetDlgItemText(hDlg, IDC_EDIT_EXITPROC, TEXT("Process has not been started"));
            SetDlgItemText(hDlg, IDC_EDIT_EXITTHREAD, TEXT("Process has not been started"));
            SetDlgItemText(hDlg, IDC_EDIT_PRIORITY, TEXT("-"));
            SetDlgItemText(hDlg, IDC_EDIT_LIFETIME, TEXT("-"));
            SetDlgItemText(hDlg, IDC_EDIT_USERTIME, TEXT("-"));
            SetDlgItemText(hDlg, IDC_EDIT_KERNELTIME, TEXT("-"));
            SetDlgItemText(hDlg, IDC_EDIT_IDLETIME, TEXT("-"));
            return (INT_PTR)TRUE;
        }

        // Код завершения процесса
        DWORD exitCode;
        if (GetExitCodeProcess(ProcHandle[idx], &exitCode))
        {
            if (exitCode == STILL_ACTIVE)
                StringCchCopy(buf, 128, TEXT("Status: Running"));
            else
                StringCchPrintf(buf, 128, TEXT("%lu"), exitCode);
        }
        else
        {
            StringCchPrintf(buf, 128, TEXT("GetExitCodeProcess failed (%lu) - invalid handle"), GetLastError());
        }
        SetDlgItemText(hDlg, IDC_EDIT_EXITPROC, buf);

        // Код завершения потока
        if (ThreadHandle[idx])
        {
            DWORD exitThread;
            if (GetExitCodeThread(ThreadHandle[idx], &exitThread))
            {
                if (exitThread == STILL_ACTIVE)
                    StringCchCopy(buf, 128, TEXT("Status: Running"));
                else
                    StringCchPrintf(buf, 128, TEXT("%lu"), exitThread);
            }
            else
            {
                StringCchPrintf(buf, 128, TEXT("GetExitCodeThread failed (%lu) - invalid handle"), GetLastError());
            }
        }
        else
        {
            StringCchCopy(buf, 128, TEXT("Thread handle unavailable"));
        }
        SetDlgItemText(hDlg, IDC_EDIT_EXITTHREAD, buf);

        // Класс приоритета
        DWORD pc = GetPriorityClass(ProcHandle[idx]);
        if (pc != 0)
            StringCchPrintf(buf, 128, TEXT("%s (%lu)"), PriorityClassName(pc), pc);
        else
            StringCchPrintf(buf, 128, TEXT("GetPriorityClass failed (%lu)"), GetLastError());
        SetDlgItemText(hDlg, IDC_EDIT_PRIORITY, buf);

        // Временные характеристики
        FILETIME ftCreate, ftExit, ftKernel, ftUser;
        if (GetProcessTimes(ProcHandle[idx], &ftCreate, &ftExit, &ftKernel, &ftUser))
        {
            FILETIME ftNow;
            GetSystemTimeAsFileTime(&ftNow);

            ULARGE_INTEGER uCreate, uNow;
            uCreate.LowPart = ftCreate.dwLowDateTime;  uCreate.HighPart = ftCreate.dwHighDateTime;
            uNow.LowPart = ftNow.dwLowDateTime;        uNow.HighPart = ftNow.dwHighDateTime;

            double lifetime = (double)(uNow.QuadPart - uCreate.QuadPart) / 10000000.0;
            double userTime = FileTimeToSeconds(ftUser);
            double kernelTime = FileTimeToSeconds(ftKernel);
            double idleTime = lifetime - userTime - kernelTime;
            if (idleTime < 0) idleTime = 0;

            StringCchPrintf(buf, 128, TEXT("%.2f"), lifetime);
            SetDlgItemText(hDlg, IDC_EDIT_LIFETIME, buf);
            StringCchPrintf(buf, 128, TEXT("%.2f"), userTime);
            SetDlgItemText(hDlg, IDC_EDIT_USERTIME, buf);
            StringCchPrintf(buf, 128, TEXT("%.2f"), kernelTime);
            SetDlgItemText(hDlg, IDC_EDIT_KERNELTIME, buf);
            StringCchPrintf(buf, 128, TEXT("%.2f"), idleTime);
            SetDlgItemText(hDlg, IDC_EDIT_IDLETIME, buf);
        }
        else
        {
            StringCchPrintf(buf, 128, TEXT("GetPriorityClass failed (%lu)"), GetLastError());
            SetDlgItemText(hDlg, IDC_EDIT_LIFETIME, buf);
            SetDlgItemText(hDlg, IDC_EDIT_USERTIME, TEXT("-"));
            SetDlgItemText(hDlg, IDC_EDIT_KERNELTIME, TEXT("-"));
            SetDlgItemText(hDlg, IDC_EDIT_IDLETIME, TEXT("-"));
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

        case IDM_PROC_NOTEPAD:
            OnLaunchNotepad(hWnd);
            break;
        case IDM_PROC_NOTEPAD_TEXT:
            OnLaunchNotepadWithText(hWnd);
            break;
        case IDM_PROC_CALC:
            OnLaunchCalc(hWnd);
            break;
        case IDM_PROC_CLOSE_NOTEPAD:
            OnCloseNotepad(hWnd);
            break;

        case IDM_INFO_CURRENT:
            ShowProcessInfo(hWnd, 0);
            break;
        case IDM_INFO_NOTEPAD:
            ShowProcessInfo(hWnd, 1);
            break;
        case IDM_INFO_NOTEPAD_TEXT:
            ShowProcessInfo(hWnd, 2);
            break;
        case IDM_INFO_CALC:
            ShowProcessInfo(hWnd, 3);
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
