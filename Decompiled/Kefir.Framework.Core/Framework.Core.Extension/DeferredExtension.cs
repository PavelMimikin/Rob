using Framework.Async.Awaiter;
using Framework.Core.Either;

namespace Framework.Core.Extension;

public static class DeferredExtension
{
	public static void Left<TLeft, TRight>(this IDeferred<IEither<TLeft, TRight>> deferred, TLeft left) where TLeft : notnull where TRight : notnull
	{
	}

	public static void Right<TLeft, TRight>(this IDeferred<IEither<TLeft, TRight>> deferred, TRight right) where TLeft : notnull where TRight : notnull
	{
	}
}
