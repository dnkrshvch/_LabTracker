#pragma once

// Иконки
#define IDI_ICON1               107
#define IDI_SMALL               108

// Ресурсы меню и акселераторов
#define IDR_MENU1               200
#define IDR_ACCELERATOR1        201

// ---- Команды меню "Файл" ----
#define IDM_FILE_NEW            1001
#define IDM_FILE_OPEN           1002
#define IDM_FILE_CLOSEDOC       1003   // вставляется динамически в WM_CREATE
#define IDM_FILE_EXIT           1004

// ---- Команды меню "Правка" ----
#define IDM_EDIT_SELECT         1010
#define IDM_EDIT_CUT            1011
#define IDM_EDIT_COPY           1012
#define IDM_EDIT_PASTE          1013

// ---- Команды меню "Справка" ----
#define IDM_HELP_HELP           1020
#define IDM_HELP_ABOUT          1021

// ---- Таблица строк (подсказки для меню) ----
// Идентификаторы совпадают с IDM_*
// (LoadString по LOWORD(wParam) из WM_MENUSELECT)

// ---- ID дочерних элементов управления ----
#define IDC_BUTTON_EXIT         1
#define IDC_LISTBOX_COLORS      2
