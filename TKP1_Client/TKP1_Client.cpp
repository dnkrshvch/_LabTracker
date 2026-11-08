#include <windows.h>
#include <stdio.h>
#include <string.h>
#include <io.h>
#include <fcntl.h>
#include <initguid.h>
#include <conio.h>
#include "IMATH.h"

int run()
{
	_setmode(_fileno(stdout), _O_U16TEXT);

	wprintf(L"Initializing COM\n");
	if (FAILED(CoInitialize(NULL)))
	{
		wprintf(L"Unable to initialize COM\n");
		return -1;
	}

	// ProgID (ANSI) -> Unicode -> CLSID
	const char* szProgID = "Math.Component.1";
	WCHAR szWideProgID[128];
	CLSID clsid;
	long lLen = MultiByteToWideChar(CP_ACP, 0, szProgID,
		(int)strlen(szProgID), szWideProgID, _countof(szWideProgID));
	szWideProgID[lLen] = L'\0';

	HRESULT hr = CLSIDFromProgID(szWideProgID, &clsid);
	if (FAILED(hr))
	{
		wprintf(L"Unable to get CLSID from ProgID. HR = %X\n", hr);
		CoUninitialize();
		return -1;
	}

	// Получить фабрику класса для CMath
	IClassFactory* pCF = NULL;
	hr = CoGetClassObject(clsid, CLSCTX_INPROC, NULL, IID_IClassFactory, (void**)&pCF);
	if (FAILED(hr))
	{
		wprintf(L"Failed to GetClassObject server instance. HR = %X\n", hr);
		CoUninitialize();
		return -1;
	}

	// С помощью фабрики класса создать экземпляр компонента и получить IUnknown
	IUnknown* pUnk = NULL;
	hr = pCF->CreateInstance(NULL, IID_IUnknown, (void**)&pUnk);
	// Освободить фабрику класса
	pCF->Release();
	if (FAILED(hr))
	{
		wprintf(L"Failed to create server instance. HR = %X\n", hr);
		CoUninitialize();
		return -1;
	}
	wprintf(L"Instance created\n");

	// Запросить интерфейс IFN_03
	IFN_03* pFn = NULL;
	hr = pUnk->QueryInterface(IID_IFN_03, (void**)&pFn);
	pUnk->Release();
	if (FAILED(hr))
	{
		wprintf(L"QueryInterface() for IFN_03 failed. HR = %X\n", hr);
		CoUninitialize();
		return -1;
	}

	int   r1 = 0;
	float r2 = 0;
	int   r3 = 0;

	pFn->Fun31(2.5, 3.7, &r1);
	wprintf(L"Fun31(2.5, 3.7) = %d\n", r1);

	pFn->Fun32(4, 5, 6, &r2);
	wprintf(L"Fun32(4, 5, 6) = %f\n", r2);

	pFn->Fun33(7, &r3);
	wprintf(L"Fun33(7) = %d\n", r3);

	// Интерфейс IVer
	IVer* pVer = NULL;
	hr = pFn->QueryInterface(IID_IVER, (void**)&pVer);
	if (SUCCEEDED(hr))
	{
		wchar_t* author = NULL;
		if (SUCCEEDED(pVer->GetAutor(&author)))
		{
			wprintf(L"Author: %s\n", author);
			CoTaskMemFree(author);
		}
		pVer->Release();
	}
	else
	{
		wprintf(L"QueryInterface for IVer failed. HR = %X\n", hr);
	}

	// Интерфейс IMath
	IMath* pMath = NULL;
	hr = pFn->QueryInterface(IID_IMATH, (void**)&pMath);
	if (SUCCEEDED(hr))
	{
		long result = 0;
		pMath->Multiply(20, 7, &result);
		wprintf(L"20 * 7 = %ld\n", result);
		pMath->Subtract(200, 123, &result);
		wprintf(L"200 - 123 = %ld\n", result);
		pMath->Release();
	}
	else
	{
		wprintf(L"QueryInterface for IMath failed. HR = %X\n", hr);
	}

	wprintf(L"Releasing instance\n");
	pFn->Release();

	wprintf(L"Shutting down COM\n");
	CoUninitialize();
	return 0;
}

int main()
{
	int rc = run();
	wprintf(L"\nPress any key to exit...\n");
	_getwch();
	return rc;
}