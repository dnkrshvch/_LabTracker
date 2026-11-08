// dllmain.h : Declaration of module class.

class CTKP3AutoSvrModule : public ATL::CAtlDllModuleT< CTKP3AutoSvrModule >
{
public :
	DECLARE_LIBID(LIBID_TKP3AutoSvrLib)
	DECLARE_REGISTRY_APPID_RESOURCEID(IDR_TKP3AUTOSVR, "{c6b55cf8-18dd-4f7a-941c-7d73249dede2}")
};

extern class CTKP3AutoSvrModule _AtlModule;
