Проект TKP5_Polygon (ЛР5, ATL ActiveX Polygon / PolyCtl) - итоговое состояние после шагов 1-6 методички.

1. Откройте TKP5_TKP5_Polygon.sln в Visual Studio 2022 ОТ ИМЕНИ АДМИНИСТРАТОРА
   (нужен компонент "C++ ATL for latest v143 build tools").
2. Платформа: x86 (Win32) или x64. Сборка: Build -> Rebuild Solution.
   После сборки DLL регистрируется автоматически (Link -> Register Output).
3. Откройте PolyCtl.htm в браузере с поддержкой ActiveX (Internet Explorer / режим IE в Edge).
   Щелчок внутри многоугольника увеличивает число сторон (ClickIn), вне его - уменьшает (ClickOut).

ProgID: TKP5_Polygon.PolyCtl.1   (версионно-независимый: TKP5_Polygon.PolyCtl)

Файлы TKP5Polygon_i.h и TKP5Polygon_i.c создаёт компилятор MIDL при первой сборке (в архиве их нет).
Если регистрация не прошла, выполните от администратора: regsvr32 <путь к TKP5_TKP5_Polygon.dll>
