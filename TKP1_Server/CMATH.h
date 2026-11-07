#pragma once
// сmath.h

#include "imath.h"

extern long g_lObjs;
extern long g_lLocks;

class CMath : public IMath, public IFN_03, public IVer
{
protected:
	// Reference count 
	long		 m_lRef;

public:
	CMath();
	~CMath();

public:
	// IUnknown 
	STDMETHOD(QueryInterface(REFIID, void**));
	STDMETHOD_(ULONG, AddRef());
	STDMETHOD_(ULONG, Release());

	// IMath 
	STDMETHOD(Add(long, long, long*));
	STDMETHOD(Subtract(long, long, long*));
	STDMETHOD(Multiply(long, long, long*));
	STDMETHOD(Divide(long, long, long*));

	// IFN_03
	STDMETHOD(Fun31(double, double, int*));
	STDMETHOD(Fun32(int, int, int, float*));
	STDMETHOD(Fun33(int, int*));

	// IVer
	STDMETHOD(GetAutor(wchar_t**));
};

class MathClassFactory : public IClassFactory
{
protected:
	long			m_lRef;

public:
	MathClassFactory();
	~MathClassFactory();

	// IUnknown 
	STDMETHOD(QueryInterface(REFIID, void**));
	STDMETHOD_(ULONG, AddRef()); STDMETHOD_(ULONG, Release());

	// IClassFactory 
	STDMETHOD(CreateInstance(LPUNKNOWN, REFIID, void**));
	STDMETHOD(LockServer(BOOL));
};