# Windows Desktop Bridge

The POC uses C# `DllImport` calls in `UnityDllImportDesktopNativeBridge` instead of a
separate native DLL. Keep future Win32/C++ plugin files in this folder if the bridge
outgrows the C# implementation.
