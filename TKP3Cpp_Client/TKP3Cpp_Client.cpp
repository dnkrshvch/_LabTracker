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
	wchar_t progid[] = L"TKP3_AutoSvr.CoMyMath.1";
	CLSID clsid;
	hr = ::CLSIDFromProgID(progid, &clsid);
	if (FAILED(hr)) {
		printf("Failed to get CLSID.Code 0x%X \n", hr); return 1;
	}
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

	printf("Get DispID for function \"Add\".\n");
	DISPID dispid;
	OLECHAR* name = (OLECHAR*)L"Add";
	hr = pIDispatch->GetIDsOfNames(IID_NULL,
		&name,
		1,
		GetUserDefaultLCID(),
		&dispid);
	if (FAILED(hr)) {
		printf("Query GetIDsOfNames failed.Code %X \n", hr);
		pIDispatch->Release(); return 1;
	}
	VARIANTARG vargs[2];
	::VariantInit(&vargs[0]);
	vargs[0].vt = VT_I4;
	vargs[0].lVal = 7;
	::VariantInit(&vargs[1]);
	vargs[1].vt = VT_I4;
	vargs[1].lVal = 20;
	DISPPARAMS param;
	param.cArgs = 2;
	param.rgvarg = vargs;
	param.cNamedArgs = 0;
	param.rgdispidNamedArgs = NULL;
	VARIANTARG varres;
	::VariantInit(&varres);
	printf("Invoke the function \"Add\".\n");
	hr = pIDispatch->Invoke(dispid,
		IID_NULL,
		GetUserDefaultLCID(),
		DISPATCH_METHOD,
		&param,
		&varres,
		NULL,
		NULL);
	if (FAILED(hr))
	{
		printf("Invoke call failed.Code 0x%X \n", hr);
		pIDispatch->Release();
		return 1;
	}
	if (varres.vt == VT_I4)
	{
		printf("Returned from component: op1 %d + op2 %d = %d\n",
			vargs[1].lVal, vargs[0].lVal, varres.lVal);
	}

	printf("Get DispID for function \"Subtract\".\n");
	name = (OLECHAR*)L"Subtract";
	hr = pIDispatch->GetIDsOfNames(IID_NULL, &name, 1, GetUserDefaultLCID(), &dispid);
	if (FAILED(hr)) {
		printf("Query GetIDsOfNames failed.Code %X \n", hr);
		pIDispatch->Release(); return 1;
	}
	vargs[0].lVal = 123;
	vargs[1].lVal = 200;
	::VariantInit(&varres);
	printf("Invoke the function \"Subtract\".\n");
	hr = pIDispatch->Invoke(dispid, IID_NULL, GetUserDefaultLCID(),
		DISPATCH_METHOD, &param, &varres, NULL, NULL);
	if (FAILED(hr))
	{
		printf("Invoke call failed.Code 0x%X \n", hr);
		pIDispatch->Release();
		return 1;
	}
	if (varres.vt == VT_I4)
	{
		printf("Returned from component: op1 %d - op2 %d = %d\n",
			vargs[1].lVal, vargs[0].lVal, varres.lVal);
	}

	printf("Get DispID for function \"Multiply\".\n");
	name = (OLECHAR*)L"Multiply";
	hr = pIDispatch->GetIDsOfNames(IID_NULL, &name, 1, GetUserDefaultLCID(), &dispid);
	if (FAILED(hr)) {
		printf("Query GetIDsOfNames failed.Code %X \n", hr);
		pIDispatch->Release(); return 1;
	}
	vargs[0].lVal = 7;
	vargs[1].lVal = 20;
	::VariantInit(&varres);
	printf("Invoke the function \"Multiply\".\n");
	hr = pIDispatch->Invoke(dispid, IID_NULL, GetUserDefaultLCID(),
		DISPATCH_METHOD, &param, &varres, NULL, NULL);
	if (FAILED(hr))
	{
		printf("Invoke call failed.Code 0x%X \n", hr);
		pIDispatch->Release();
		return 1;
	}
	if (varres.vt == VT_I4)
	{
		printf("Returned from component: op1 %d * op2 %d = %d\n",
			vargs[1].lVal, vargs[0].lVal, varres.lVal);
	}

	printf("Get DispID for function \"Divide\".\n");
	name = (OLECHAR*)L"Divide";
	hr = pIDispatch->GetIDsOfNames(IID_NULL, &name, 1, GetUserDefaultLCID(), &dispid);
	if (FAILED(hr)) {
		printf("Query GetIDsOfNames failed.Code %X \n", hr);
		pIDispatch->Release(); return 1;
	}
	vargs[0].lVal = 5;
	vargs[1].lVal = 100;
	::VariantInit(&varres);
	printf("Invoke the function \"Divide\".\n");
	hr = pIDispatch->Invoke(dispid, IID_NULL, GetUserDefaultLCID(),
		DISPATCH_METHOD, &param, &varres, NULL, NULL);
	if (FAILED(hr))
	{
		printf("Invoke call failed.Code 0x%X \n", hr);
		pIDispatch->Release();
		return 1;
	}
	if (varres.vt == VT_I4)
	{
		printf("Returned from component: op1 %d / op2 %d = %d\n",
			vargs[1].lVal, vargs[0].lVal, varres.lVal);
	}

	pIDispatch->Release();
	pIDispatch = NULL;

	wchar_t progid2[] = L"TKP3_AutoSvr.CoFn03.1";
	hr = ::CLSIDFromProgID(progid2, &clsid);
	if (FAILED(hr)) {
		printf("Failed to get CLSID.Code 0x%X \n", hr); return 1;
	}
	hr = ::CoCreateInstance(clsid, NULL, clsctx, IID_IDispatch,
		(void**)&pIDispatch);
	if (FAILED(hr))
	{
		printf("Create instance failed.Code 0x%X \n", hr);
		OleUninitialize();
		return 1;
	}
	printf("CoCreateInstance succeeded.\n");

	printf("Get DispID for function \"Fun31\".\n");
	name = (OLECHAR*)L"Fun31";
	hr = pIDispatch->GetIDsOfNames(IID_NULL, &name, 1, GetUserDefaultLCID(), &dispid);
	if (FAILED(hr)) {
		printf("Query GetIDsOfNames failed.Code %X \n", hr);
		pIDispatch->Release(); return 1;
	}
	VARIANTARG fargs[3];
	::VariantInit(&fargs[0]);
	fargs[0].vt = VT_R8;
	fargs[0].dblVal = 3.7;
	::VariantInit(&fargs[1]);
	fargs[1].vt = VT_R8;
	fargs[1].dblVal = 2.5;
	DISPPARAMS fparam;
	fparam.cArgs = 2;
	fparam.rgvarg = fargs;
	fparam.cNamedArgs = 0;
	fparam.rgdispidNamedArgs = NULL;
	::VariantInit(&varres);
	printf("Invoke the function \"Fun31\".\n");
	hr = pIDispatch->Invoke(dispid, IID_NULL, GetUserDefaultLCID(),
		DISPATCH_METHOD, &fparam, &varres, NULL, NULL);
	if (FAILED(hr))
	{
		printf("Invoke call failed.Code 0x%X \n", hr);
		pIDispatch->Release();
		return 1;
	}
	if (varres.vt == VT_I4)
	{
		printf("Returned from component: Fun31(%.1f, %.1f) = %d\n",
			fargs[1].dblVal, fargs[0].dblVal, varres.lVal);
	}

	printf("Get DispID for function \"Fun32\".\n");
	name = (OLECHAR*)L"Fun32";
	hr = pIDispatch->GetIDsOfNames(IID_NULL, &name, 1, GetUserDefaultLCID(), &dispid);
	if (FAILED(hr)) {
		printf("Query GetIDsOfNames failed.Code %X \n", hr);
		pIDispatch->Release(); return 1;
	}
	::VariantInit(&fargs[0]);
	fargs[0].vt = VT_I4;
	fargs[0].lVal = 6;
	::VariantInit(&fargs[1]);
	fargs[1].vt = VT_I4;
	fargs[1].lVal = 5;
	::VariantInit(&fargs[2]);
	fargs[2].vt = VT_I4;
	fargs[2].lVal = 4;
	fparam.cArgs = 3;
	::VariantInit(&varres);
	printf("Invoke the function \"Fun32\".\n");
	hr = pIDispatch->Invoke(dispid, IID_NULL, GetUserDefaultLCID(),
		DISPATCH_METHOD, &fparam, &varres, NULL, NULL);
	if (FAILED(hr))
	{
		printf("Invoke call failed.Code 0x%X \n", hr);
		pIDispatch->Release();
		return 1;
	}
	if (varres.vt == VT_R4)
	{
		printf("Returned from component: Fun32(%d, %d, %d) = %f\n",
			fargs[2].lVal, fargs[1].lVal, fargs[0].lVal, varres.fltVal);
	}

	printf("Get DispID for function \"Fun33\".\n");
	name = (OLECHAR*)L"Fun33";
	hr = pIDispatch->GetIDsOfNames(IID_NULL, &name, 1, GetUserDefaultLCID(), &dispid);
	if (FAILED(hr)) {
		printf("Query GetIDsOfNames failed.Code %X \n", hr);
		pIDispatch->Release(); return 1;
	}
	::VariantInit(&fargs[0]);
	fargs[0].vt = VT_I4;
	fargs[0].lVal = 7;
	fparam.cArgs = 1;
	::VariantInit(&varres);
	printf("Invoke the function \"Fun33\".\n");
	hr = pIDispatch->Invoke(dispid, IID_NULL, GetUserDefaultLCID(),
		DISPATCH_METHOD, &fparam, &varres, NULL, NULL);
	if (FAILED(hr))
	{
		printf("Invoke call failed.Code 0x%X \n", hr);
		pIDispatch->Release();
		return 1;
	}
	if (varres.vt == VT_I4)
	{
		printf("Returned from component: Fun33(%d) = %d\n",
			fargs[0].lVal, varres.lVal);
	}

	pIDispatch->Release();
	OleUninitialize();
	return 0;
}
