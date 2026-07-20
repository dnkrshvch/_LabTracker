//{{NO_DEPENDENCIES}}
// resource.h
// Идентификаторы ресурсов приложения <Фамилия>_thread_lb
//
#define IDS_APP_TITLE                   103
#define IDD_ABOUTBOX                    103
#define IDM_ABOUT                       104
#define IDM_EXIT                        105
#define IDI_THREAD_LB                   107
#define IDI_SMALL                       108
#define IDC_THREAD_LB                   109   // имя класса окна и ID меню

// ---- Меню "Поток 1" (индекс потока = 1) ----
#define IDM_T1_CREATE                   200
#define IDM_T1_CREATE_SUSPENDED         201
#define IDM_T1_SUSPEND                  202
#define IDM_T1_RESUME                   203
#define IDM_T1_TERMINATE                204
#define IDM_T1_PRIO_UP                  205
#define IDM_T1_PRIO_DOWN                206

// ---- Меню "Поток 2" (индекс потока = 2) ----
#define IDM_T2_CREATE                   210
#define IDM_T2_CREATE_SUSPENDED         211
#define IDM_T2_SUSPEND                  212
#define IDM_T2_RESUME                   213
#define IDM_T2_TERMINATE                214
#define IDM_T2_PRIO_UP                  215
#define IDM_T2_PRIO_DOWN                216

// ---- Меню "Информация о потоках" ----
#define IDM_INFO_PRIMARY                220
#define IDM_INFO_T1                     221
#define IDM_INFO_T2                     222

// ---- Диалог "Информация о потоке" ----
#define IDD_THREADINFO                  300
#define IDC_LIST_THREADINFO             301
#define IDC_STATIC                      (-1)

#ifdef APSTUDIO_INVOKED
#ifndef APSTUDIO_READONLY_SYMBOLS
#define _APS_NEXT_RESOURCE_VALUE        310
#define _APS_NEXT_COMMAND_VALUE         230
#define _APS_NEXT_CONTROL_VALUE         1000
#define _APS_NEXT_SYMED_VALUE           110
#endif
#endif
