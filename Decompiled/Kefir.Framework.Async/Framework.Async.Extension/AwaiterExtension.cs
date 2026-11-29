using Framework.Async.Awaiter;

namespace Framework.Async.Extension;

public static class AwaiterExtension
{
	public static IAwaiter<T> ToAsync<T>(this T result) where T : notnull
	{
		return null;
	}
}
