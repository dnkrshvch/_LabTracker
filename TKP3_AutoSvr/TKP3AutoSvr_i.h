

/* this ALWAYS GENERATED file contains the definitions for the interfaces */


 /* File created by MIDL compiler version 8.01.0628 */
/* at Tue Jan 19 06:14:07 2038
 */
/* Compiler settings for TKP3AutoSvr.idl:
    Oicf, W1, Zp8, env=Win32 (32b run), target_arch=X86 8.01.0628 
    protocol : dce , ms_ext, c_ext, robust
    error checks: allocation ref bounds_check enum stub_data 
    VC __declspec() decoration level: 
         __declspec(uuid()), __declspec(selectany), __declspec(novtable)
         DECLSPEC_UUID(), MIDL_INTERFACE()
*/
/* @@MIDL_FILE_HEADING(  ) */



/* verify that the <rpcndr.h> version is high enough to compile this file*/
#ifndef __REQUIRED_RPCNDR_H_VERSION__
#define __REQUIRED_RPCNDR_H_VERSION__ 500
#endif

#include "rpc.h"
#include "rpcndr.h"

#ifndef __RPCNDR_H_VERSION__
#error this stub requires an updated version of <rpcndr.h>
#endif /* __RPCNDR_H_VERSION__ */

#ifndef COM_NO_WINDOWS_H
#include "windows.h"
#include "ole2.h"
#endif /*COM_NO_WINDOWS_H*/

#ifndef __TKP3AutoSvr_i_h__
#define __TKP3AutoSvr_i_h__

#if defined(_MSC_VER) && (_MSC_VER >= 1020)
#pragma once
#endif

#ifndef DECLSPEC_XFGVIRT
#if defined(_CONTROL_FLOW_GUARD_XFG)
#define DECLSPEC_XFGVIRT(base, func) __declspec(xfg_virtual(base, func))
#else
#define DECLSPEC_XFGVIRT(base, func)
#endif
#endif

/* Forward Declarations */ 

#ifndef __IMyMath_FWD_DEFINED__
#define __IMyMath_FWD_DEFINED__
typedef interface IMyMath IMyMath;

#endif 	/* __IMyMath_FWD_DEFINED__ */


#ifndef __IFn03_FWD_DEFINED__
#define __IFn03_FWD_DEFINED__
typedef interface IFn03 IFn03;

#endif 	/* __IFn03_FWD_DEFINED__ */


#ifndef __CoMyMath_FWD_DEFINED__
#define __CoMyMath_FWD_DEFINED__

#ifdef __cplusplus
typedef class CoMyMath CoMyMath;
#else
typedef struct CoMyMath CoMyMath;
#endif /* __cplusplus */

#endif 	/* __CoMyMath_FWD_DEFINED__ */


#ifndef __CoFn03_FWD_DEFINED__
#define __CoFn03_FWD_DEFINED__

#ifdef __cplusplus
typedef class CoFn03 CoFn03;
#else
typedef struct CoFn03 CoFn03;
#endif /* __cplusplus */

#endif 	/* __CoFn03_FWD_DEFINED__ */


/* header files for imported files */
#include "oaidl.h"
#include "ocidl.h"
#include "shobjidl.h"

#ifdef __cplusplus
extern "C"{
#endif 


#ifndef __IMyMath_INTERFACE_DEFINED__
#define __IMyMath_INTERFACE_DEFINED__

/* interface IMyMath */
/* [unique][nonextensible][dual][uuid][object] */ 


EXTERN_C const IID IID_IMyMath;

#if defined(__cplusplus) && !defined(CINTERFACE)
    
    MIDL_INTERFACE("13173b7a-7354-4ef3-87ea-64388236ff2f")
    IMyMath : public IDispatch
    {
    public:
        virtual /* [helpstring][id] */ HRESULT STDMETHODCALLTYPE Add( 
            /* [in] */ LONG op1,
            /* [in] */ LONG op2,
            /* [retval][out] */ LONG *pResult) = 0;
        
        virtual /* [helpstring][id] */ HRESULT STDMETHODCALLTYPE Subtract( 
            /* [in] */ LONG op1,
            /* [in] */ LONG op2,
            /* [retval][out] */ LONG *pResult) = 0;
        
        virtual /* [helpstring][id] */ HRESULT STDMETHODCALLTYPE Multiply( 
            /* [in] */ LONG op1,
            /* [in] */ LONG op2,
            /* [retval][out] */ LONG *pResult) = 0;
        
        virtual /* [helpstring][id] */ HRESULT STDMETHODCALLTYPE Divide( 
            /* [in] */ LONG op1,
            /* [in] */ LONG op2,
            /* [retval][out] */ LONG *pResult) = 0;
        
    };
    
    
#else 	/* C style interface */

    typedef struct IMyMathVtbl
    {
        BEGIN_INTERFACE
        
        DECLSPEC_XFGVIRT(IUnknown, QueryInterface)
        HRESULT ( STDMETHODCALLTYPE *QueryInterface )( 
            IMyMath * This,
            /* [in] */ REFIID riid,
            /* [annotation][iid_is][out] */ 
            _COM_Outptr_  void **ppvObject);
        
        DECLSPEC_XFGVIRT(IUnknown, AddRef)
        ULONG ( STDMETHODCALLTYPE *AddRef )( 
            IMyMath * This);
        
        DECLSPEC_XFGVIRT(IUnknown, Release)
        ULONG ( STDMETHODCALLTYPE *Release )( 
            IMyMath * This);
        
        DECLSPEC_XFGVIRT(IDispatch, GetTypeInfoCount)
        HRESULT ( STDMETHODCALLTYPE *GetTypeInfoCount )( 
            IMyMath * This,
            /* [out] */ UINT *pctinfo);
        
        DECLSPEC_XFGVIRT(IDispatch, GetTypeInfo)
        HRESULT ( STDMETHODCALLTYPE *GetTypeInfo )( 
            IMyMath * This,
            /* [in] */ UINT iTInfo,
            /* [in] */ LCID lcid,
            /* [out] */ ITypeInfo **ppTInfo);
        
        DECLSPEC_XFGVIRT(IDispatch, GetIDsOfNames)
        HRESULT ( STDMETHODCALLTYPE *GetIDsOfNames )( 
            IMyMath * This,
            /* [in] */ REFIID riid,
            /* [size_is][in] */ LPOLESTR *rgszNames,
            /* [range][in] */ UINT cNames,
            /* [in] */ LCID lcid,
            /* [size_is][out] */ DISPID *rgDispId);
        
        DECLSPEC_XFGVIRT(IDispatch, Invoke)
        /* [local] */ HRESULT ( STDMETHODCALLTYPE *Invoke )( 
            IMyMath * This,
            /* [annotation][in] */ 
            _In_  DISPID dispIdMember,
            /* [annotation][in] */ 
            _In_  REFIID riid,
            /* [annotation][in] */ 
            _In_  LCID lcid,
            /* [annotation][in] */ 
            _In_  WORD wFlags,
            /* [annotation][out][in] */ 
            _In_  DISPPARAMS *pDispParams,
            /* [annotation][out] */ 
            _Out_opt_  VARIANT *pVarResult,
            /* [annotation][out] */ 
            _Out_opt_  EXCEPINFO *pExcepInfo,
            /* [annotation][out] */ 
            _Out_opt_  UINT *puArgErr);
        
        DECLSPEC_XFGVIRT(IMyMath, Add)
        /* [helpstring][id] */ HRESULT ( STDMETHODCALLTYPE *Add )( 
            IMyMath * This,
            /* [in] */ LONG op1,
            /* [in] */ LONG op2,
            /* [retval][out] */ LONG *pResult);
        
        DECLSPEC_XFGVIRT(IMyMath, Subtract)
        /* [helpstring][id] */ HRESULT ( STDMETHODCALLTYPE *Subtract )( 
            IMyMath * This,
            /* [in] */ LONG op1,
            /* [in] */ LONG op2,
            /* [retval][out] */ LONG *pResult);
        
        DECLSPEC_XFGVIRT(IMyMath, Multiply)
        /* [helpstring][id] */ HRESULT ( STDMETHODCALLTYPE *Multiply )( 
            IMyMath * This,
            /* [in] */ LONG op1,
            /* [in] */ LONG op2,
            /* [retval][out] */ LONG *pResult);
        
        DECLSPEC_XFGVIRT(IMyMath, Divide)
        /* [helpstring][id] */ HRESULT ( STDMETHODCALLTYPE *Divide )( 
            IMyMath * This,
            /* [in] */ LONG op1,
            /* [in] */ LONG op2,
            /* [retval][out] */ LONG *pResult);
        
        END_INTERFACE
    } IMyMathVtbl;

    interface IMyMath
    {
        CONST_VTBL struct IMyMathVtbl *lpVtbl;
    };

    

#ifdef COBJMACROS


#define IMyMath_QueryInterface(This,riid,ppvObject)	\
    ( (This)->lpVtbl -> QueryInterface(This,riid,ppvObject) ) 

#define IMyMath_AddRef(This)	\
    ( (This)->lpVtbl -> AddRef(This) ) 

#define IMyMath_Release(This)	\
    ( (This)->lpVtbl -> Release(This) ) 


#define IMyMath_GetTypeInfoCount(This,pctinfo)	\
    ( (This)->lpVtbl -> GetTypeInfoCount(This,pctinfo) ) 

#define IMyMath_GetTypeInfo(This,iTInfo,lcid,ppTInfo)	\
    ( (This)->lpVtbl -> GetTypeInfo(This,iTInfo,lcid,ppTInfo) ) 

#define IMyMath_GetIDsOfNames(This,riid,rgszNames,cNames,lcid,rgDispId)	\
    ( (This)->lpVtbl -> GetIDsOfNames(This,riid,rgszNames,cNames,lcid,rgDispId) ) 

#define IMyMath_Invoke(This,dispIdMember,riid,lcid,wFlags,pDispParams,pVarResult,pExcepInfo,puArgErr)	\
    ( (This)->lpVtbl -> Invoke(This,dispIdMember,riid,lcid,wFlags,pDispParams,pVarResult,pExcepInfo,puArgErr) ) 


#define IMyMath_Add(This,op1,op2,pResult)	\
    ( (This)->lpVtbl -> Add(This,op1,op2,pResult) ) 

#define IMyMath_Subtract(This,op1,op2,pResult)	\
    ( (This)->lpVtbl -> Subtract(This,op1,op2,pResult) ) 

#define IMyMath_Multiply(This,op1,op2,pResult)	\
    ( (This)->lpVtbl -> Multiply(This,op1,op2,pResult) ) 

#define IMyMath_Divide(This,op1,op2,pResult)	\
    ( (This)->lpVtbl -> Divide(This,op1,op2,pResult) ) 

#endif /* COBJMACROS */


#endif 	/* C style interface */




#endif 	/* __IMyMath_INTERFACE_DEFINED__ */


#ifndef __IFn03_INTERFACE_DEFINED__
#define __IFn03_INTERFACE_DEFINED__

/* interface IFn03 */
/* [unique][nonextensible][dual][uuid][object] */ 


EXTERN_C const IID IID_IFn03;

#if defined(__cplusplus) && !defined(CINTERFACE)
    
    MIDL_INTERFACE("cb34f25e-a1e9-4dab-bf62-a40f720cf969")
    IFn03 : public IDispatch
    {
    public:
        virtual /* [helpstring][id] */ HRESULT STDMETHODCALLTYPE Fun31( 
            /* [in] */ DOUBLE a,
            /* [in] */ DOUBLE b,
            /* [retval][out] */ LONG *pResult) = 0;
        
        virtual /* [helpstring][id] */ HRESULT STDMETHODCALLTYPE Fun32( 
            /* [in] */ LONG a,
            /* [in] */ LONG b,
            /* [in] */ LONG c,
            /* [retval][out] */ FLOAT *pResult) = 0;
        
        virtual /* [helpstring][id] */ HRESULT STDMETHODCALLTYPE Fun33( 
            /* [in] */ LONG nIn,
            /* [retval][out] */ LONG *pOut) = 0;
        
    };
    
    
#else 	/* C style interface */

    typedef struct IFn03Vtbl
    {
        BEGIN_INTERFACE
        
        DECLSPEC_XFGVIRT(IUnknown, QueryInterface)
        HRESULT ( STDMETHODCALLTYPE *QueryInterface )( 
            IFn03 * This,
            /* [in] */ REFIID riid,
            /* [annotation][iid_is][out] */ 
            _COM_Outptr_  void **ppvObject);
        
        DECLSPEC_XFGVIRT(IUnknown, AddRef)
        ULONG ( STDMETHODCALLTYPE *AddRef )( 
            IFn03 * This);
        
        DECLSPEC_XFGVIRT(IUnknown, Release)
        ULONG ( STDMETHODCALLTYPE *Release )( 
            IFn03 * This);
        
        DECLSPEC_XFGVIRT(IDispatch, GetTypeInfoCount)
        HRESULT ( STDMETHODCALLTYPE *GetTypeInfoCount )( 
            IFn03 * This,
            /* [out] */ UINT *pctinfo);
        
        DECLSPEC_XFGVIRT(IDispatch, GetTypeInfo)
        HRESULT ( STDMETHODCALLTYPE *GetTypeInfo )( 
            IFn03 * This,
            /* [in] */ UINT iTInfo,
            /* [in] */ LCID lcid,
            /* [out] */ ITypeInfo **ppTInfo);
        
        DECLSPEC_XFGVIRT(IDispatch, GetIDsOfNames)
        HRESULT ( STDMETHODCALLTYPE *GetIDsOfNames )( 
            IFn03 * This,
            /* [in] */ REFIID riid,
            /* [size_is][in] */ LPOLESTR *rgszNames,
            /* [range][in] */ UINT cNames,
            /* [in] */ LCID lcid,
            /* [size_is][out] */ DISPID *rgDispId);
        
        DECLSPEC_XFGVIRT(IDispatch, Invoke)
        /* [local] */ HRESULT ( STDMETHODCALLTYPE *Invoke )( 
            IFn03 * This,
            /* [annotation][in] */ 
            _In_  DISPID dispIdMember,
            /* [annotation][in] */ 
            _In_  REFIID riid,
            /* [annotation][in] */ 
            _In_  LCID lcid,
            /* [annotation][in] */ 
            _In_  WORD wFlags,
            /* [annotation][out][in] */ 
            _In_  DISPPARAMS *pDispParams,
            /* [annotation][out] */ 
            _Out_opt_  VARIANT *pVarResult,
            /* [annotation][out] */ 
            _Out_opt_  EXCEPINFO *pExcepInfo,
            /* [annotation][out] */ 
            _Out_opt_  UINT *puArgErr);
        
        DECLSPEC_XFGVIRT(IFn03, Fun31)
        /* [helpstring][id] */ HRESULT ( STDMETHODCALLTYPE *Fun31 )( 
            IFn03 * This,
            /* [in] */ DOUBLE a,
            /* [in] */ DOUBLE b,
            /* [retval][out] */ LONG *pResult);
        
        DECLSPEC_XFGVIRT(IFn03, Fun32)
        /* [helpstring][id] */ HRESULT ( STDMETHODCALLTYPE *Fun32 )( 
            IFn03 * This,
            /* [in] */ LONG a,
            /* [in] */ LONG b,
            /* [in] */ LONG c,
            /* [retval][out] */ FLOAT *pResult);
        
        DECLSPEC_XFGVIRT(IFn03, Fun33)
        /* [helpstring][id] */ HRESULT ( STDMETHODCALLTYPE *Fun33 )( 
            IFn03 * This,
            /* [in] */ LONG nIn,
            /* [retval][out] */ LONG *pOut);
        
        END_INTERFACE
    } IFn03Vtbl;

    interface IFn03
    {
        CONST_VTBL struct IFn03Vtbl *lpVtbl;
    };

    

#ifdef COBJMACROS


#define IFn03_QueryInterface(This,riid,ppvObject)	\
    ( (This)->lpVtbl -> QueryInterface(This,riid,ppvObject) ) 

#define IFn03_AddRef(This)	\
    ( (This)->lpVtbl -> AddRef(This) ) 

#define IFn03_Release(This)	\
    ( (This)->lpVtbl -> Release(This) ) 


#define IFn03_GetTypeInfoCount(This,pctinfo)	\
    ( (This)->lpVtbl -> GetTypeInfoCount(This,pctinfo) ) 

#define IFn03_GetTypeInfo(This,iTInfo,lcid,ppTInfo)	\
    ( (This)->lpVtbl -> GetTypeInfo(This,iTInfo,lcid,ppTInfo) ) 

#define IFn03_GetIDsOfNames(This,riid,rgszNames,cNames,lcid,rgDispId)	\
    ( (This)->lpVtbl -> GetIDsOfNames(This,riid,rgszNames,cNames,lcid,rgDispId) ) 

#define IFn03_Invoke(This,dispIdMember,riid,lcid,wFlags,pDispParams,pVarResult,pExcepInfo,puArgErr)	\
    ( (This)->lpVtbl -> Invoke(This,dispIdMember,riid,lcid,wFlags,pDispParams,pVarResult,pExcepInfo,puArgErr) ) 


#define IFn03_Fun31(This,a,b,pResult)	\
    ( (This)->lpVtbl -> Fun31(This,a,b,pResult) ) 

#define IFn03_Fun32(This,a,b,c,pResult)	\
    ( (This)->lpVtbl -> Fun32(This,a,b,c,pResult) ) 

#define IFn03_Fun33(This,nIn,pOut)	\
    ( (This)->lpVtbl -> Fun33(This,nIn,pOut) ) 

#endif /* COBJMACROS */


#endif 	/* C style interface */




#endif 	/* __IFn03_INTERFACE_DEFINED__ */



#ifndef __TKP3AutoSvrLib_LIBRARY_DEFINED__
#define __TKP3AutoSvrLib_LIBRARY_DEFINED__

/* library TKP3AutoSvrLib */
/* [version][uuid] */ 


EXTERN_C const IID LIBID_TKP3AutoSvrLib;

EXTERN_C const CLSID CLSID_CoMyMath;

#ifdef __cplusplus

class DECLSPEC_UUID("c0f03c98-8f35-4f3a-b3eb-1d622f6e92e1")
CoMyMath;
#endif

EXTERN_C const CLSID CLSID_CoFn03;

#ifdef __cplusplus

class DECLSPEC_UUID("95865da5-5f10-4939-bfff-afd3b5bddcad")
CoFn03;
#endif
#endif /* __TKP3AutoSvrLib_LIBRARY_DEFINED__ */

/* Additional Prototypes for ALL interfaces */

/* end of Additional Prototypes */

#ifdef __cplusplus
}
#endif

#endif


