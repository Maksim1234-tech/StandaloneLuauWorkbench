#include "ModuleAPI.h"

#if defined(_WIN32)
    #define WIN32_LEAN_AND_MEAN
    #include <Windows.h>

    // Keep DllMain deliberately minimal. VM initialization happens through Luau_Create.
    BOOL WINAPI DllMain(HINSTANCE, DWORD, LPVOID)
    {
        return TRUE;
    }
#endif
