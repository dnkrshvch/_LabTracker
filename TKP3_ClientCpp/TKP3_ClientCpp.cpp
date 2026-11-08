#include <windows.h>
#include <stdio.h>
#include <conio.h>
#include "TKP3AutoSvr_i.h"
#include "TKP3AutoSvr_i.c"

static int run()
{
	printf("Initializing COM\n");
	if (FAILED(CoInitialize(NULL)))
	{
		printf("Unable to initialize COM\n");
		return -1;
	}

	IMyMath* pMath = NULL;
	HRESULT hr = CoCreateInstance(CLSID_CoMyMath, NULL, CLSCTX_INPROC_SERVER,
		IID_IMyMath, (void**)&pMath);
	if (FAILED(hr))
	{
		printf("Failed to create CoMyMath. HR = %X\n", hr);
		CoUninitialize();
		return -1;
	}
	printf("CoMyMath created\n");

	LONG result = 0;
	pMath->Add(20, 7, &result);         printf("20 + 7 = %ld\n", result);
	pMath->Subtract(200, 123, &result); printf("200 - 123 = %ld\n", result);
	pMath->Multiply(20, 7, &result);    printf("20 * 7 = %ld\n", result);
	pMath->Divide(100, 5, &result);     printf("100 / 5 = %ld\n", result);
	pMath->Release();

	IFn03* pFn = NULL;
	hr = CoCreateInstance(CLSID_CoFn03, NULL, CLSCTX_INPROC_SERVER,
		IID_IFn03, (void**)&pFn);
	if (FAILED(hr))
	{
		printf("Failed to create CoFn03. HR = %X\n", hr);
		CoUninitialize();
		return -1;
	}
	printf("CoFn03 created\n");

	LONG r1 = 0, r3 = 0;
	FLOAT r2 = 0;
	pFn->Fun31(2.5, 3.7, &r1); printf("Fun31(2.5, 3.7) = %ld\n", r1);
	pFn->Fun32(4, 5, 6, &r2);  printf("Fun32(4, 5, 6) = %f\n", r2);
	pFn->Fun33(7, &r3);        printf("Fun33(7) = %ld\n", r3);
	pFn->Release();

	printf("Shutting down COM\n");
	CoUninitialize();
	return 0;
}

int main()
{
	int rc = run();
	printf("\nPress any key to exit...\n");
	_getch();
	return rc;
}