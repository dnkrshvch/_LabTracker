#pragma once
#include <windows.h>

// imath.h 
//  

// {5B301699-7592-4E9D-9740-4DF06B13C17F}
DEFINE_GUID(CLSID_CMATH,
	0x5b301699, 0x7592, 0x4e9d, 0x97, 0x40, 0x4d, 0xf0, 0x6b, 0x13, 0xc1, 0x7f);

// {27010C3D-A5D6-4EEA-8C0A-F9EE5DE05D63}
DEFINE_GUID(IID_IMATH,
	0x27010c3d, 0xa5d6, 0x4eea, 0x8c, 0xa, 0xf9, 0xee, 0x5d, 0xe0, 0x5d, 0x63);

class IMath : public IUnknown
{
public:
	STDMETHOD(Add(long, long, long*)) PURE;
	STDMETHOD(Subtract(long, long, long*)) PURE;
	STDMETHOD(Multiply(long, long, long*)) PURE;
	STDMETHOD(Divide(long, long, long*)) PURE;
};

// {BE02EF4D-A479-4F17-98BA-8517067A7839}
DEFINE_GUID(IID_IFN_03,
	0xbe02ef4d, 0xa479, 0x4f17, 0x98, 0xba, 0x85, 0x17, 0x06, 0x7a, 0x78, 0x39);

// {19AA2DCE-AC69-4DEA-9F41-4DEDDAAF3113}
DEFINE_GUID(IID_IVER,
	0x19aa2dce, 0xac69, 0x4dea, 0x9f, 0x41, 0x4d, 0xed, 0xda, 0xaf, 0x31, 0x13);

class IFN_03 : public IUnknown
{
public:
	STDMETHOD(Fun31(double, double, int*)) PURE;
	STDMETHOD(Fun32(int, int, int, float*)) PURE;
	STDMETHOD(Fun33(int, int*)) PURE;
};

class IVer : public IUnknown
{
public:
	STDMETHOD(GetAutor(wchar_t**)) PURE;
};