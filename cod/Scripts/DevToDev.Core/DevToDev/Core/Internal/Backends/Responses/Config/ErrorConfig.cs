using System.Runtime.CompilerServices;

namespace DevToDev.Core.Internal.Backends.Responses.Config
{
	internal sealed class ErrorConfig : BaseConfig
	{
		[CompilerGenerated]
		private readonly string _003CJson_003Ek__BackingField;

		[CompilerGenerated]
		private readonly string _003CError_003Ek__BackingField;

		[CompilerGenerated]
		private readonly int _003CStatusCode_003Ek__BackingField;

		[CompilerGenerated]
		private readonly string _003CStatusCodeDescription_003Ek__BackingField;

		public string Json
		{
			[CompilerGenerated]
			get
			{
				return _003CJson_003Ek__BackingField;
			}
		}

		public string Error
		{
			[CompilerGenerated]
			get
			{
				return _003CError_003Ek__BackingField;
			}
		}

		public int StatusCode
		{
			[CompilerGenerated]
			get
			{
				return _003CStatusCode_003Ek__BackingField;
			}
		}

		public string StatusCodeDescription
		{
			[CompilerGenerated]
			get
			{
				return _003CStatusCodeDescription_003Ek__BackingField;
			}
		}

		public ErrorConfig(string json, string error, int statusCode, string statusCodeDescription)
		{
		}
	}
}
