using System.ComponentModel;
using UnityEngine.Networking;

namespace UnityEngine.ResourceManagement.ResourceProviders
{
	[DisplayName("Cached File Provider")]
	public class CachedFileProvider : ResourceProviderBase
	{
		internal class InternalOp
		{
			private CachedFileProvider m_Provider;

			private UnityWebRequestAsyncOperation m_RequestOperation;

			private WebRequestQueueOperation m_RequestQueueOperation;

			private ProvideHandle m_PI;

			private bool m_IgnoreFailures;

			private bool m_Complete;

			private int m_Timeout;

			private string m_CachePath;

			private float GetPercentComplete()
			{
				return 0f;
			}

			public void Start(ProvideHandle provideHandle, CachedFileProvider rawProvider)
			{
			}

			private bool WaitForCompletionHandler()
			{
				return false;
			}

			private void RequestOperation_completed(AsyncOperation op)
			{
			}

			protected virtual void SendWebRequest(string remotePath, string cachePath)
			{
			}
		}

		public override void Provide(ProvideHandle provideHandle)
		{
		}
	}
}
