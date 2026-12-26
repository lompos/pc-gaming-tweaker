using System.Runtime.InteropServices;

// Windows-Bibliotheken nur aus System32 laden. Sonst könnte eine untergeschobene DLL neben der .exe Adminrechte bekommen.
[assembly: DefaultDllImportSearchPaths(DllImportSearchPath.System32)]
