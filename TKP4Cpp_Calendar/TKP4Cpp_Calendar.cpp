#include <windows.h>
#include <stdio.h>

int main()
{
	DWORD clsctx;
	clsctx = CLSCTX_INPROC_SERVER;
	HRESULT hr = OleInitialize(NULL);
	if (FAILED(hr))
	{
		printf("Failed to initialize. Code 0x%X \n", hr); return 1;
	}
	wchar_t progid[] = L"MSCAL.\u041a\u0430\u043b\u0435\u043d\u0434\u0430\u0440\u044c.7";
	CLSID clsid;
	hr = ::CLSIDFromProgID(progid, &clsid);
	if (FAILED(hr)) {
		printf("Failed to get CLSID.Code 0x%X \n", hr);
		OleUninitialize(); return 1;
	}
	// Create the component.
	IDispatch* pIDispatch = NULL;
	hr = ::CoCreateInstance(clsid, NULL, clsctx, IID_IDispatch,
		(void**)&pIDispatch);
	if (FAILED(hr))
	{
		printf("Create instance failed.Code 0x%X \n", hr);
		OleUninitialize();
		return 1;
	}
	printf("CoCreateInstance succeeded.\n");

	printf("Get DispID for \"Day\".\n");
	DISPID dispidProp;
	OLECHAR* nameProp = (OLECHAR*)L"Day";
	hr = pIDispatch->GetIDsOfNames(IID_NULL, &nameProp, 1, GetUserDefaultLCID(),
		&dispidProp);
	if (FAILED(hr))
	{
		printf("Query GetIDsOfNames Prop failed.Code %X \n", hr);
		pIDispatch->Release(); OleUninitialize(); return 1;
	}
	// Build up the parameters for the invoke call.
	VARIANTARG vargsProp;
	::VariantInit(&vargsProp);
	vargsProp.vt = VT_I4;
	vargsProp.lVal = 15;
	// Fill in the DISPPARAMS structure.
	DISPID dispPropPut = DISPID_PROPERTYPUT;
	DISPPARAMS paramProp;
	paramProp.cArgs = 1;
	paramProp.rgvarg = &vargsProp;
	paramProp.cNamedArgs = 1;
	paramProp.rgdispidNamedArgs = &dispPropPut;
	printf("Invoke the Prop put \"Day\" = 15.\n");
	hr = pIDispatch->Invoke(dispidProp, IID_NULL, GetUserDefaultLCID(),
		DISPATCH_PROPERTYPUT, &paramProp, NULL, NULL, NULL);
	if (FAILED(hr))
	{
		printf("Invoke call Prop Put failed.Code 0x%X \n", hr);
		pIDispatch->Release(); OleUninitialize(); return 1;
	}
	paramProp.cArgs = 0;
	paramProp.rgvarg = NULL;
	paramProp.cNamedArgs = 0;
	paramProp.rgdispidNamedArgs = NULL;
	VARIANTARG varresProp;
	::VariantInit(&varresProp);
	printf("Invoke the Prop Get \"Day\".\n");
	hr = pIDispatch->Invoke(dispidProp, IID_NULL, GetUserDefaultLCID(),
		DISPATCH_PROPERTYGET, &paramProp, &varresProp, NULL, NULL);
	if (FAILED(hr))
	{
		printf("Invoke call Prop Get failed.Code 0x%X \n", hr);
		pIDispatch->Release(); OleUninitialize(); return 1;
	}
	// Display the returned Value (тип может быть VT_I2 или VT_I4 - приводим к VT_I4).
	VARIANT varint;
	::VariantInit(&varint);
	if (SUCCEEDED(::VariantChangeType(&varint, &varresProp, 0, VT_I4)))
	{
		printf("Returned from component: Day %d \n", varint.lVal);
	}

	pIDispatch->Release();
	OleUninitialize();
	return 0;
}