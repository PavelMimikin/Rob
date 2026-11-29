using System;

namespace Framework.Async.Awaiter;

public interface IDeferred<in T> where T : notnull
{
	void Complete(T result);

	void ThrowException(Exception exception);
}
