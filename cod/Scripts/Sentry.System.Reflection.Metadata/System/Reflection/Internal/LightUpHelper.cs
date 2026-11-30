using System.Runtime.CompilerServices;

namespace System.Reflection.Internal
{
	[NullableContext(1)]
	[Nullable(0)]
	internal static class LightUpHelper
	{
		internal static Type GetType(string typeName, params string[] assemblyNames)
		{
			return null;
		}

		internal static MethodInfo GetMethod(Type type, string name, params Type[] parameterTypes)
		{
			return null;
		}
	}
}
