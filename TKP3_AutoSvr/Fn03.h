// Fn03.h : Declaration of the CFn03

#pragma once
#include "resource.h"       // main symbols



#include "TKP3AutoSvr_i.h"



#if defined(_WIN32_WCE) && !defined(_CE_DCOM) && !defined(_CE_ALLOW_SINGLE_THREADED_OBJECTS_IN_MTA)
#error "Single-threaded COM objects are not properly supported on Windows CE platform, such as the Windows Mobile platforms that do not include full DCOM support. Define _CE_ALLOW_SINGLE_THREADED_OBJECTS_IN_MTA to force ATL to support creating single-thread COM object's and allow use of it's single-threaded COM object implementations. The threading model in your rgs file was set to 'Free' as that is the only threading model supported in non DCOM Windows CE platforms."
#endif

using namespace ATL;


// CFn03

class ATL_NO_VTABLE CFn03 :
	public CComObjectRootEx<CComSingleThreadModel>,
	public CComCoClass<CFn03, &CLSID_CoFn03>,
	public IDispatchImpl<IFn03, &IID_IFn03, &LIBID_TKP3AutoSvrLib, /*wMajor =*/ 1, /*wMinor =*/ 0>
{
public:
	CFn03()
	{
	}

DECLARE_REGISTRY_RESOURCEID(107)


BEGIN_COM_MAP(CFn03)
	COM_INTERFACE_ENTRY(IFn03)
	COM_INTERFACE_ENTRY(IDispatch)
END_COM_MAP()



	DECLARE_PROTECT_FINAL_CONSTRUCT()

	HRESULT FinalConstruct()
	{
		return S_OK;
	}

	void FinalRelease()
	{
	}

public:

	STDMETHOD(Fun31)(DOUBLE a, DOUBLE b, LONG* pResult);
	STDMETHOD(Fun32)(LONG a, LONG b, LONG c, FLOAT* pResult);
	STDMETHOD(Fun33)(LONG nIn, LONG* pOut);

};

OBJECT_ENTRY_AUTO(__uuidof(CoFn03), CFn03)
