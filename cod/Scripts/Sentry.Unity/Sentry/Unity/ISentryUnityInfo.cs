using System.Runtime.CompilerServices;

namespace Sentry.Unity
{
	[NullableContext(2)]
	public interface ISentryUnityInfo
	{
		bool IL2CPP { get; }

		Il2CppMethods Il2CppMethods { get; }
	}
}
