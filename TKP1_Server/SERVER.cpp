#include <windows.h> 
#include <initguid.h> 
#include "Registry.h"
#include "CMATH.h"

long g_lObjs = 0;
long g_lLocks = 0;
const wchar_t g_szFriendlyName[] = L"TCP_Lab2 Math Component 50322";
const wchar_t g_szVerIndProgID[] = L"Math.Component";
const wchar_t g_szProgID[] = L"Math.Component.1";

STDAPI DllGetClassObject(REFCLSID rclsid, REFIID riid, void** ppv)
{
	HRESULT hr;
	MathClassFactory* pCF;

	pCF = 0;

	// Make sure the CLSID is for our Expression component
	if (rclsid != CLSID_CMATH)
		return(E_FAIL);

	pCF = new MathClassFactory;

	if (pCF == 0)
		return(E_OUTOFMEMORY);

	hr = pCF->QueryInterface(riid, ppv);

	// Check for failure of QueryInterface
	if (FAILED(hr))
	{
		delete pCF;
		pCF = 0;
	}
	return hr;
}

STDAPI DllCanUnloadNow(void)
{
	if (g_lObjs || g_lLocks)
		return(S_FALSE);
	else
		return(S_OK);
}

static HMODULE g_hModule = NULL;

BOOL APIENTRY DllMain(HMODULE hModule, DWORD reason, LPVOID)
{
	if (reason == DLL_PROCESS_ATTACH) g_hModule = hModule;
	return TRUE;
}

STDAPI DllRegisterServer()
{
	return RegisterServer(g_hModule, CLSID_CMATH,
		g_szFriendlyName, g_szVerIndProgID, g_szProgID);
}

STDAPI DllUnregisterServer()
{
	return UnregisterServer(CLSID_CMATH, g_szVerIndProgID, g_szProgID);
}
