#pragma once
#ifndef __Registry_H__
#define __Registry_H__

#include <windows.h>

HRESULT RegisterServer(HMODULE hModule,
	const CLSID& clsid,
	const wchar_t* szFriendlyName,
	const wchar_t* szVerIndProgID,
	const wchar_t* szProgID);
HRESULT UnregisterServer(const CLSID& clsid,
	const wchar_t* szVerIndProgID,
	const wchar_t* szProgID);
#endif