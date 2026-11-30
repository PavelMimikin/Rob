using System;
using System.Runtime.CompilerServices;
using UnityEngine.ResourceManagement.ResourceLocations;

namespace UnityEngine.ResourceManagement.Exceptions
{
	public class ProviderException : OperationException
	{
		[CompilerGenerated]
		private readonly IResourceLocation _003CLocation_003Ek__BackingField;

		public IResourceLocation Location
		{
			[CompilerGenerated]
			get
			{
				return _003CLocation_003Ek__BackingField;
			}
		}

		public ProviderException(string message, IResourceLocation location = null, Exception innerException = null)
			: base(null)
		{
		}
	}
}
