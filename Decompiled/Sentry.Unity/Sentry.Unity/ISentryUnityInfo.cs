namespace Sentry.Unity;

public interface ISentryUnityInfo
{
	bool IL2CPP { get; }

	Il2CppMethods? Il2CppMethods { get; }
}
