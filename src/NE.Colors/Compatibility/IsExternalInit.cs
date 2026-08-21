// The compiler emits a reference to this type for every `init` accessor, and netstandard2.1 does not ship
// it. Declared here rather than pulled from a polyfill package so the library keeps having no dependencies.
// The namespace is dictated by the compiler, so IDE0130 cannot hold here.
#pragma warning disable IDE0130

using System.ComponentModel;

namespace System.Runtime.CompilerServices;

[EditorBrowsable(EditorBrowsableState.Never)]
internal static class IsExternalInit
{
}
