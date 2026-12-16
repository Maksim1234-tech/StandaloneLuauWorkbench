#pragma once

#include "ModuleAPI.h"

#include <mutex>
#include <string>

struct lua_State;

struct LuauRuntime
{
    lua_State* state = nullptr;
    std::mutex mutex;
};

namespace luau_module
{
    void CopyDiagnostic(const std::string& message, char* destination, size_t capacity);
}
