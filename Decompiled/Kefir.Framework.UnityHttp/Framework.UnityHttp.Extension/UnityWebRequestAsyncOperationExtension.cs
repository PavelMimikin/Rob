using Framework.Async.Awaiter;
using UnityEngine.Networking;

namespace Framework.UnityHttp.Extension;

public static class UnityWebRequestAsyncOperationExtension
{
	public static IAwaiter<Result> GetAwaiter(this UnityWebRequestAsyncOperation operation)
	{
		return null;
	}
}
