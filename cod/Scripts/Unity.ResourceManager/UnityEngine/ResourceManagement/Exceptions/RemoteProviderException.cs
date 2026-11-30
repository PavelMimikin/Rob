using System;
using System.Runtime.CompilerServices;
using UnityEngine.ResourceManagement.ResourceLocations;
using UnityEngine.ResourceManagement.Util;

namespace UnityEngine.ResourceManagement.Exceptions
{
	public class RemoteProviderException : ProviderException
	{
		[CompilerGenerated]
		private readonly UnityWebRequestResult _003CWebRequestResult_003Ek__BackingField;

		public override string Message
		{
			get
			{
				return null;
			}
		}

		public UnityWebRequestResult WebRequestResult
		{
			[CompilerGenerated]
			get
			{
				return _003CWebRequestResult_003Ek__BackingField;
			}
		}

		public RemoteProviderException(string message, IResourceLocation location = null, UnityWebRequestResult uwrResult = null, Exception innerException = null)
			: base(null)
		{
		}

		public override string ToString()
		{
			return null;
		}
	}
}
