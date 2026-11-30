using System.Runtime.CompilerServices;
using Framework.Async.Awaiter;

namespace Framework.Async.Extension
{
	public static class AwaiterExtension
	{
		[NullableContext(1)]
		public static IAwaiter<T> ToAsync<T>(this T result)
		{
			return null;
		}
	}
}
