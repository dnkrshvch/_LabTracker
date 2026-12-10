// dllmain.h : Declaration of module class.

class CTKP5PolygonModule : public ATL::CAtlDllModuleT< CTKP5PolygonModule >
{
public :
	DECLARE_LIBID(LIBID_TKP5PolygonLib)
	DECLARE_REGISTRY_APPID_RESOURCEID(IDR_POLYGON, "{38A39341-0A07-4433-8C1A-C9C6B16997EC}")
};

extern class CTKP5PolygonModule _AtlModule;
