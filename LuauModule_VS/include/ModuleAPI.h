#pragma once

#include <stddef.h>
#include <stdint.h>

#if defined(_WIN32)
    #if defined(LUAUMODULE_EXPORTS)
        #define LUAUMODULE_API __declspec(dllexport)
    #else
        #define LUAUMODULE_API __declspec(dllimport)
    #endif
    #define LUAUMODULE_CALL __cdecl
#else
    #define LUAUMODULE_API
    #define LUAUMODULE_CALL
#endif

#ifdef __cplusplus
extern "C" {
#endif

typedef struct LuauRuntime LuauRuntime;

typedef enum LuauResult
{
    LUAU_RESULT_OK = 0,
    LUAU_RESULT_INVALID_ARGUMENT = 1,
    LUAU_RESULT_OUT_OF_MEMORY = 2,
    LUAU_RESULT_COMPILE_ERROR = 3,
    LUAU_RESULT_RUNTIME_ERROR = 4,
    LUAU_RESULT_INTERNAL_ERROR = 5
} LuauResult;

/*
 * Creates an isolated standalone Luau VM.
 * The returned handle must be released with Luau_Destroy.
 */
LUAUMODULE_API LuauResult LUAUMODULE_CALL
Luau_Create(LuauRuntime** out_runtime);

/*
 * Executes source code in the runtime represented by runtime.
 * error_buffer may be null when error_capacity is zero.
 * On failure, a null-terminated diagnostic is copied when capacity permits.
 */
LUAUMODULE_API LuauResult LUAUMODULE_CALL
Luau_Execute(
    LuauRuntime* runtime,
    const char* source,
    size_t source_length,
    char* error_buffer,
    size_t error_capacity);

/* Releases the VM and its associated resources. */
LUAUMODULE_API void LUAUMODULE_CALL
Luau_Destroy(LuauRuntime* runtime);

/* Returns the module API version (currently 1). */
LUAUMODULE_API uint32_t LUAUMODULE_CALL
Luau_GetApiVersion(void);

#ifdef __cplusplus
}
#endif
