#include "Runtime.h"

#include <cstring>
#include <new>

#include "lua.h"
#include "lualib.h"
#include "Luau/Compiler.h"

namespace luau_module
{
    void CopyDiagnostic(const std::string& message, char* destination, size_t capacity)
    {
        if (destination == nullptr || capacity == 0)
            return;

        const size_t count = (message.size() < capacity - 1)
            ? message.size()
            : capacity - 1;

        if (count != 0)
            std::memcpy(destination, message.data(), count);

        destination[count] = '\0';
    }
}

extern "C" LuauResult LUAUMODULE_CALL Luau_Create(LuauRuntime** out_runtime)
{
    if (out_runtime == nullptr)
        return LUAU_RESULT_INVALID_ARGUMENT;

    *out_runtime = nullptr;

    try
    {
        auto runtime = new LuauRuntime();
        runtime->state = luaL_newstate();

        if (runtime->state == nullptr)
        {
            delete runtime;
            return LUAU_RESULT_OUT_OF_MEMORY;
        }

        // Standard standalone Luau libraries. This VM is not connected to Roblox.
        luaL_openlibs(runtime->state);

        *out_runtime = runtime;
        return LUAU_RESULT_OK;
    }
    catch (const std::bad_alloc&)
    {
        return LUAU_RESULT_OUT_OF_MEMORY;
    }
    catch (...)
    {
        return LUAU_RESULT_INTERNAL_ERROR;
    }
}

extern "C" LuauResult LUAUMODULE_CALL Luau_Execute(
    LuauRuntime* runtime,
    const char* source,
    size_t source_length,
    char* error_buffer,
    size_t error_capacity)
{
    if (error_buffer != nullptr && error_capacity > 0)
        error_buffer[0] = '\0';

    if (runtime == nullptr || runtime->state == nullptr ||
        (source == nullptr && source_length != 0))
    {
        return LUAU_RESULT_INVALID_ARGUMENT;
    }

    if (source_length == 0)
        return LUAU_RESULT_OK;

    try
    {
        std::lock_guard<std::mutex> lock(runtime->mutex);

        const std::string source_text(source, source_length);
        const std::string bytecode = Luau::compile(source_text);
        const char* chunk_name = "=LuauModule";
        const int load_status = luau_load(
            runtime->state,
            chunk_name,
            bytecode.data(),
            bytecode.size(),
            0);

        if (load_status != 0)
        {
            const char* message = lua_tostring(runtime->state, -1);
            luau_module::CopyDiagnostic(
                message != nullptr ? message : "Unknown Luau compile error.",
                error_buffer,
                error_capacity);
            lua_pop(runtime->state, 1);
            return LUAU_RESULT_COMPILE_ERROR;
        }

        const int call_status = lua_pcall(runtime->state, 0, 0, 0);
        if (call_status != 0)
        {
            const char* message = lua_tostring(runtime->state, -1);
            luau_module::CopyDiagnostic(
                message != nullptr ? message : "Unknown Luau runtime error.",
                error_buffer,
                error_capacity);
            lua_pop(runtime->state, 1);
            return LUAU_RESULT_RUNTIME_ERROR;
        }

        return LUAU_RESULT_OK;
    }
    catch (...)
    {
        luau_module::CopyDiagnostic(
            "Unexpected native exception in Luau_Execute.",
            error_buffer,
            error_capacity);
        return LUAU_RESULT_INTERNAL_ERROR;
    }
}

extern "C" void LUAUMODULE_CALL Luau_Destroy(LuauRuntime* runtime)
{
    if (runtime == nullptr)
        return;

    {
        std::lock_guard<std::mutex> lock(runtime->mutex);
        if (runtime->state != nullptr)
        {
            lua_close(runtime->state);
            runtime->state = nullptr;
        }
    }

    delete runtime;
}

extern "C" uint32_t LUAUMODULE_CALL Luau_GetApiVersion(void)
{
    return 1;
}
