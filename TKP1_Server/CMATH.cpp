// CMath.cpp 
#include <windows.h> 
#include "CMATH.h"

// Math class implementation
// Constructors
CMath::CMath()
{
	m_lRef = 0;

	// Увеличить значение внешнего Cчетчика объектов 
	InterlockedIncrement(&g_lObjs);
}
// The destructor 
CMath::~CMath()
{
	// Уменьшить значение внешнего Cчетчика объектов 
	InterlockedDecrement(&g_lObjs);
}
STDMETHODIMP CMath::QueryInterface(REFIID riid, void** ppv)
{
	*ppv = 0;
	if (riid == IID_IUnknown || riid == IID_IMATH)
		*ppv = static_cast<IMath*>(this);
	else if (riid == IID_IFN_03)
		*ppv = static_cast<IFN_03*>(this);
	else if (riid == IID_IVER)
		*ppv = static_cast<IVer*>(this);

	if (*ppv)
	{
		AddRef();
		return S_OK;
	}
	return E_NOINTERFACE;
}

STDMETHODIMP_(ULONG) CMath::AddRef()
{
	return InterlockedIncrement(&m_lRef);
}
STDMETHODIMP_(ULONG) CMath::Release()
{
	if (InterlockedDecrement(&m_lRef) == 0)
	{
		delete this; return 0;
	}
	return m_lRef;
}

STDMETHODIMP CMath::Add(long lOp1, long lOp2, long* pResult)
{
	*pResult = lOp1 + lOp2;
	return S_OK;
}

STDMETHODIMP CMath::Subtract(long lOp1, long lOp2, long* pResult)
{
	*pResult = lOp1 - lOp2;
	return S_OK;
}

STDMETHODIMP CMath::Multiply(long lOp1, long lOp2, long* pResult)
{
	*pResult = lOp1 * lOp2;
	return S_OK;
}

STDMETHODIMP CMath::Divide(long lOp1, long lOp2, long* pResult)
{
	if (lOp2 == 0) return E_INVALIDARG;
	*pResult = lOp1 / lOp2;
	return S_OK;
}

STDMETHODIMP CMath::Fun31(double a, double b, int* pResult)
{
	if (!pResult) return E_POINTER;
	*pResult = (int)(a + b);
	return S_OK;
}

STDMETHODIMP CMath::Fun32(int a, int b, int c, float* pResult)
{
	if (!pResult) return E_POINTER;
	*pResult = (a + b + c) / 3.0f;
	return S_OK;
}

STDMETHODIMP CMath::Fun33(int in, int* out)
{
	if (!out) return E_POINTER;
	*out = in * in;
	return S_OK;
}

STDMETHODIMP CMath::GetAutor(wchar_t** author)
{
	if (!author) return E_POINTER;
	const wchar_t* s = L"Битюкова, группа 50322";
	size_t n = wcslen(s) + 1;
	*author = (wchar_t*)CoTaskMemAlloc(n * sizeof(wchar_t));
	if (!*author) return E_OUTOFMEMORY;
	wcscpy_s(*author, n, s);
	return S_OK;
}

MathClassFactory::MathClassFactory()
{
	m_lRef = 0;
}

MathClassFactory::~MathClassFactory() {}

STDMETHODIMP MathClassFactory::QueryInterface(REFIID riid, void** ppv)
{
	*ppv = 0;

	if (riid == IID_IUnknown || riid == IID_IClassFactory)
		*ppv = this;

	if (*ppv)
	{
		AddRef();
		return S_OK;
	}

	return(E_NOINTERFACE);
}
STDMETHODIMP_(ULONG) MathClassFactory::AddRef()
{
	return InterlockedIncrement(&m_lRef);
}

STDMETHODIMP_(ULONG) MathClassFactory::Release()
{
	if (InterlockedDecrement(&m_lRef) == 0)
	{
		delete this;
		return 0;
	}
	return m_lRef;
}

STDMETHODIMP MathClassFactory::CreateInstance(LPUNKNOWN pUnkOuter, REFIID riid, void** ppvObj)
{
	CMath* pMath;
	HRESULT hr;
	*ppvObj = 0;
	pMath = new CMath;
	if (pMath == 0)
		return(E_OUTOFMEMORY);
	hr = pMath->QueryInterface(riid, ppvObj);
	if (FAILED(hr))
		delete pMath;
	return hr;
}
STDMETHODIMP MathClassFactory::LockServer(BOOL fLock)
{
	if (fLock)
		InterlockedIncrement(&g_lLocks);
	else
		InterlockedDecrement(&g_lLocks);
	return S_OK;
}