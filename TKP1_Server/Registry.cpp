#define _CRT_SECURE_NO_WARNINGS
#include <Windows.h>
#include <objbase.h>
#include <assert.h>
#include "Registry.h"

BOOL setKeyAndValue(const wchar_t* szKey,
	const wchar_t* szSubkey,
	const wchar_t* szValue);

void CLSIDtoStr(const CLSID& clsid,
	wchar_t* szCLSID,
	int length);

LONG recursiveDeleteKey(HKEY hKeyParent, const wchar_t* szKeyChild);

const int CLSID_STRING_SIZE = 39;
const int KEY_NAME_SIZE = 1024;

HRESULT RegisterServer(HMODULE hModule,
	const CLSID& clsid,
	const wchar_t* szFriendlyName,
	const wchar_t* szVerIndProgID,
	const wchar_t* szProgID)
{
	wchar_t szModule[1024];
	DWORD dwResult =
		::GetModuleFileNameW(hModule,
			szModule,
			sizeof(szModule) / sizeof(wchar_t));
	assert(dwResult != 0);

	wchar_t szCLSID[CLSID_STRING_SIZE];
	CLSIDtoStr(clsid, szCLSID, sizeof(szCLSID) / sizeof(szCLSID[0]));

	wchar_t szKey[KEY_NAME_SIZE];
	lstrcpyW(szKey, L"CLSID\\");
	lstrcatW(szKey, szCLSID);

	setKeyAndValue(szKey, NULL, szFriendlyName);
	setKeyAndValue(szKey, L"InprocServer32", szModule);
	setKeyAndValue(szKey, L"ProgID", szProgID);
	setKeyAndValue(szKey, L"VersionIndependentProgID", szVerIndProgID);

	setKeyAndValue(szVerIndProgID, NULL, szFriendlyName);
	setKeyAndValue(szVerIndProgID, L"CLSID", szCLSID);
	setKeyAndValue(szVerIndProgID, L"CurVer", szProgID);

	setKeyAndValue(szProgID, NULL, szFriendlyName);
	setKeyAndValue(szProgID, L"CLSID", szCLSID);

	return S_OK;
}

HRESULT UnregisterServer(const CLSID& clsid,
	const wchar_t* szVerIndProgID,
	const wchar_t* szProgID)
{
	wchar_t szCLSID[CLSID_STRING_SIZE];
	CLSIDtoStr(clsid, szCLSID, sizeof(szCLSID) / sizeof(szCLSID[0]));

	wchar_t szKey[128];
	lstrcpyW(szKey, L"CLSID\\");
	lstrcatW(szKey, szCLSID);

	LONG lResult = recursiveDeleteKey(HKEY_CLASSES_ROOT, szKey);
	assert((lResult == ERROR_SUCCESS) || (lResult == ERROR_FILE_NOT_FOUND));

	lResult = recursiveDeleteKey(HKEY_CLASSES_ROOT, szVerIndProgID);
	assert((lResult == ERROR_SUCCESS) || (lResult == ERROR_FILE_NOT_FOUND));

	lResult = recursiveDeleteKey(HKEY_CLASSES_ROOT, szProgID);
	assert((lResult == ERROR_SUCCESS) || (lResult == ERROR_FILE_NOT_FOUND));

	return S_OK;
}

void CLSIDtoStr(const CLSID& clsid,
	wchar_t* szCLSID,
	int length)
{
	assert(length >= CLSID_STRING_SIZE);
	LPOLESTR wszCLSID = NULL;
	HRESULT hr = StringFromCLSID(clsid, &wszCLSID);
	assert(SUCCEEDED(hr));
	if (SUCCEEDED(hr) && wszCLSID != NULL)
	{
		lstrcpyW(szCLSID, wszCLSID);
		CoTaskMemFree(wszCLSID);
	}
}

LONG recursiveDeleteKey(HKEY hKeyParent, const wchar_t* lpszKeyChild)
{
	HKEY hKeyChild;
	LONG lRes = RegOpenKeyExW(hKeyParent, lpszKeyChild, 0,
		KEY_ALL_ACCESS, &hKeyChild);
	if (lRes != ERROR_SUCCESS)
	{
		return lRes;
	}

	FILETIME time;
	wchar_t szBuffer[256];
	DWORD dwSize = 256;
	while (RegEnumKeyExW(hKeyChild, 0, szBuffer, &dwSize, NULL,
		NULL, NULL, &time) == S_OK)
	{
		lRes = recursiveDeleteKey(hKeyChild, szBuffer);
		if (lRes != ERROR_SUCCESS)
		{
			RegCloseKey(hKeyChild);
			return lRes;
		}
		dwSize = 256;
	}

	RegCloseKey(hKeyChild);
	return RegDeleteKeyW(hKeyParent, lpszKeyChild);
}

BOOL setKeyAndValue(const wchar_t* szKey,
	const wchar_t* szSubkey,
	const wchar_t* szValue)
{
	HKEY hKey;
	wchar_t szKeyBuf[KEY_NAME_SIZE];

	lstrcpyW(szKeyBuf, szKey);
	if (szSubkey != NULL)
	{
		lstrcatW(szKeyBuf, L"\\");
		lstrcatW(szKeyBuf, szSubkey);
	}

	long lResult = RegCreateKeyExW(HKEY_CLASSES_ROOT,
		szKeyBuf,
		0, NULL, REG_OPTION_NON_VOLATILE,
		KEY_ALL_ACCESS, NULL,
		&hKey, NULL);
	if (lResult != ERROR_SUCCESS)
	{
		return FALSE;
	}

	if (szValue != NULL)
	{
		DWORD size = (DWORD)(2 * (lstrlenW(szValue) + 1));
		RegSetValueExW(hKey, NULL, 0, REG_SZ,
			(const BYTE*)szValue, size);
	}
	RegCloseKey(hKey);
	return TRUE;
}