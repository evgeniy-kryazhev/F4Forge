#pragma once

// Recent MSVC STL headers advertise this C++23 trait to every version of Clang.
// Let the parser see it only when its bundled compiler implements the builtin.
#if defined(__clang__) && __has_include(<yvals_core.h>)
#include <yvals_core.h>
#if !__has_builtin(__builtin_is_implicit_lifetime)
#undef __cpp_lib_is_implicit_lifetime
#endif
#endif
