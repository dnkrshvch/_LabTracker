#include "pch.h"
#include "Fn03.h"

STDMETHODIMP CFn03::Fun31(DOUBLE a, DOUBLE b, LONG* pResult)
{
	if (!pResult) return E_POINTER;
	*pResult = (LONG)(a + b);
	return S_OK;
}

STDMETHODIMP CFn03::Fun32(LONG a, LONG b, LONG c, FLOAT* pResult)
{
	if (!pResult) return E_POINTER;
	*pResult = (a + b + c) / 3.0f;
	return S_OK;
}

STDMETHODIMP CFn03::Fun33(LONG nIn, LONG* pOut)
{
	if (!pOut) return E_POINTER;
	*pOut = nIn * nIn;
	return S_OK;
}