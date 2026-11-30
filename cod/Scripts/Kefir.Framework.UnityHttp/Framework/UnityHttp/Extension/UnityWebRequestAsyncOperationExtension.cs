using System.Runtime.CompilerServices;
using Framework.Async.Awaiter;
using UnityEngine.Networking;

namespace Framework.UnityHttp.Extension
{
	public static class UnityWebRequestAsyncOperationExtension
	{
		[System.Runtime.CompilerServices.NullableContext(1)]
		public static IAwaiter<Result> GetAwaiter(this UnityWebRequestAsyncOperation operation)
		{
			return null;
		}
	}
}
