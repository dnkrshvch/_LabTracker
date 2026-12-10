#include "pch.h"
#include "MyMath.h"

STDMETHODIMP CMyMath::Add(LONG op1, LONG op2, LONG* pResult)
{
	*pResult = op1 + op2;
	return S_OK;
}

STDMETHODIMP CMyMath::Subtract(LONG op1, LONG op2, LONG* pResult)
{
	*pResult = op1 - op2;
	return S_OK;
}

STDMETHODIMP CMyMath::Multiply(LONG op1, LONG op2, LONG* pResult)
{
	*pResult = op1 * op2;
	return S_OK;
}

STDMETHODIMP CMyMath::Divide(LONG op1, LONG op2, LONG* pResult)
{
	if (op2 == 0) return E_INVALIDARG;
	*pResult = op1 / op2;
	return S_OK;
}