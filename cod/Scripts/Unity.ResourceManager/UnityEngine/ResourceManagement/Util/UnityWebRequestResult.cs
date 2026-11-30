using System.Runtime.CompilerServices;
using UnityEngine.Networking;

namespace UnityEngine.ResourceManagement.Util
{
	public class UnityWebRequestResult
	{
		[CompilerGenerated]
		private readonly long _003CResponseCode_003Ek__BackingField;

		[CompilerGenerated]
		private readonly Result _003CResult_003Ek__BackingField;

		[CompilerGenerated]
		private readonly string _003CMethod_003Ek__BackingField;

		[CompilerGenerated]
		private readonly string _003CUrl_003Ek__BackingField;

		public string Error { get; set; }

		public long ResponseCode
		{
			[CompilerGenerated]
			get
			{
				return _003CResponseCode_003Ek__BackingField;
			}
		}

		public Result Result
		{
			[CompilerGenerated]
			get
			{
				//IL_0001: Unknown result type (might be due to invalid IL or missing references)
				return _003CResult_003Ek__BackingField;
			}
		}

		public string Method
		{
			[CompilerGenerated]
			get
			{
				return _003CMethod_003Ek__BackingField;
			}
		}

		public string Url
		{
			[CompilerGenerated]
			get
			{
				return _003CUrl_003Ek__BackingField;
			}
		}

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
}
