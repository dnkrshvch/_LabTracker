#include <windows.h>
#include <tchar.h>

//-- Prototypes -------------------
// Предварительное объявление оконной процедуры.
// CALLBACK — соглашение о вызове WinAPI.
// HWND — дескриптор окна.
// UINT — тип сообщения.
// WPARAM и LPARAM — дополнительные параметры сообщения.
LRESULT CALLBACK SimWndProc(HWND, UINT, WPARAM, LPARAM);

//-- Global Variables ------------
// Головная функция
int APIENTRY _tWinMain(HINSTANCE hInstance, HINSTANCE hPrevInstance,
	LPTSTR lpszCmdLine, int nCmdShow)
{
	WNDCLASSEX wc;
	MSG msg;
	HWND hWnd;
	memset(&wc, 0, sizeof(WNDCLASSEX));
	wc.cbSize = sizeof(WNDCLASSEX);
	wc.lpszClassName = TEXT("SimpleClassName"); wc.lpfnWndProc = SimWndProc;
	wc.style = CS_VREDRAW | CS_HREDRAW; wc.hInstance = hInstance;
	wc.hIcon = LoadIcon(NULL, MAKEINTRESOURCE(IDI_QUESTION));
	wc.hCursor = LoadCursor(NULL, IDC_WAIT);
	wc.hbrBackground = CreateSolidBrush(RGB(200, 300, 400));
	wc.lpszMenuName = NULL;
	wc.cbClsExtra = 0;
	wc.cbWndExtra = 0;

	if (!RegisterClassEx(&wc))
	{
		MessageBox(NULL, TEXT("Ошибка регистрации класса окна!"),
			TEXT("Ошибка"), MB_OK | MB_ICONERROR); return FALSE;
	}
	hWnd = CreateWindowEx(NULL,
		TEXT("SimpleClassName"),
		TEXT("Simple Application with Message handling"),
		WS_OVERLAPPEDWINDOW,
		100, 100, 400, 600,
		NULL,
		NULL,
		hInstance,
		NULL); if (!hWnd) { MessageBox(NULL, TEXT("Окно не создано!"), TEXT("Ошибка"), MB_OK | MB_ICONERROR); return FALSE; }
	ShowWindow(hWnd, nCmdShow);
	UpdateWindow(hWnd);
	while (GetMessage(&msg, NULL, 0, 0))
	{
		DispatchMessage(&msg);
	}
	return msg.wParam;
}
// Оконная процедура - реагирование на сообщения
LRESULT CALLBACK SimWndProc(HWND hWnd, UINT msg,
	WPARAM wParam, LPARAM lParam)
{
	switch (msg)
	{
	case WM_PAINT: // Вывод при обновлении окна 
	{
		HDC hDC;
		PAINTSTRUCT ps;
		hDC = BeginPaint(hWnd, &ps); // Получение контекста для
		// обновления окна
		TextOut(hDC, 10, 10, TEXT("Hello, World!"), 13); // Вывод //в контекст - клиентскую область окна
		EndPaint(hWnd, &ps); // Завершение обновления окна 
	} break;
	case WM_DESTROY: // Завершение работы приложения { PostQuitMessage( 0 ); // Посылка WM_QUIT приложению } break;
	default: // Вызов "Обработчика по умолчанию"
	{
		return(DefWindowProc(hWnd, msg, wParam, lParam));
	}
	}

	return FALSE;// Для ветвей с "break"
}