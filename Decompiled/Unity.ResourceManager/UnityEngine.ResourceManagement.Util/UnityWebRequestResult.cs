using System.Runtime.CompilerServices;
using UnityEngine.Networking;

namespace UnityEngine.ResourceManagement.Util;

public class UnityWebRequestResult
{
	public string Error { get; set; }

	public long ResponseCode { get; }

	public Result Result
	{
		[CompilerGenerated]
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			return field;
		}
	}

	public string Method { get; }

	public string Url { get; }

	public UnityWebRequestResult(UnityWebRequest request)
	{
	}

	public override string ToString()
	{
		return null;
	}

	public bool ShouldRetryDownloadError()
	{
		return false;
	}
}
