#include "ModuleAPI.h"

#include <iostream>
#include <string>
#include <vector>

int main()
{
    LuauRuntime* runtime = nullptr;
    const LuauResult create_result = Luau_Create(&runtime);

    if (create_result != LUAU_RESULT_OK || runtime == nullptr)
    {
        std::cerr << "Luau_Create failed: " << static_cast<int>(create_result) << '\n';
        return 1;
    }

    const std::string script =
        "local total = 0\n"
        "for i = 1, 5 do total += i end\n"
        "print('Luau standalone result:', total)\n";

    std::vector<char> diagnostic(2048, '\0');
    const LuauResult result = Luau_Execute(
        runtime,
        script.data(),
        script.size(),
        diagnostic.data(),
        diagnostic.size());

    if (result != LUAU_RESULT_OK)
    {
        std::cerr << "Execution failed (" << static_cast<int>(result)
                  << "): " << diagnostic.data() << '\n';
    }

    Luau_Destroy(runtime);
    return result == LUAU_RESULT_OK ? 0 : 2;
}
