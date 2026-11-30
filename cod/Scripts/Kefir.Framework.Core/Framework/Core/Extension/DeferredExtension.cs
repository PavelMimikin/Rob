using System.Runtime.CompilerServices;
using Framework.Async.Awaiter;
using Framework.Core.Either;

namespace Framework.Core.Extension
{
	[System.Runtime.CompilerServices.NullableContext(1)]
	[System.Runtime.CompilerServices.Nullable(0)]
	public static class DeferredExtension
	{
		public static void Left<TLeft, TRight>(this IDeferred<IEither<TLeft, TRight>> deferred, TLeft left)
		{
		}

		public static void Right<TLeft, TRight>(this IDeferred<IEither<TLeft, TRight>> deferred, TRight right)
		{
		}
	}
}
