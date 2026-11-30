using System.Runtime.CompilerServices;

namespace DevToDev.Core.Internal.Networks
{
	internal sealed class RequestHeader
	{
		[CompilerGenerated]
		private readonly string _003CKey_003Ek__BackingField;

		[CompilerGenerated]
		private readonly string _003CValue_003Ek__BackingField;

		[CompilerGenerated]
		private readonly bool _003CIsNeedBase64Encode_003Ek__BackingField;

		public string Key
		{
			[CompilerGenerated]
			get
			{
				return _003CKey_003Ek__BackingField;
			}
		}

		public string Value
		{
			[CompilerGenerated]
			get
			{
				return _003CValue_003Ek__BackingField;
			}
		}

		public bool IsNeedBase64Encode
		{
			[CompilerGenerated]
			get
			{
				return _003CIsNeedBase64Encode_003Ek__BackingField;
			}
		}

		public RequestHeader(string key, string value, bool isNeedBase64Encode)
		{
		}
	}
}
