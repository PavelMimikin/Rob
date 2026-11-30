using System;
using System.Runtime.CompilerServices;

namespace Framework.Async.Awaiter
{
	[NullableContext(1)]
	public interface IDeferred<in T>
	{
		void Complete(T result);

		void ThrowException(Exception exception);
	}
}
