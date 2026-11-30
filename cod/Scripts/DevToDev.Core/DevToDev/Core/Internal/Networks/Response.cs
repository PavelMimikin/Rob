using System.Runtime.CompilerServices;

namespace DevToDev.Core.Internal.Networks
{
	public sealed class Response
	{
		[CompilerGenerated]
		private readonly ResponseStatusCode _003CStatusCode_003Ek__BackingField;

		[CompilerGenerated]
		private readonly int _003CStatusCodeValue_003Ek__BackingField;

		[CompilerGenerated]
		private readonly string _003CStatusCodeDescription_003Ek__BackingField;

		[CompilerGenerated]
		private readonly string _003CContentAsString_003Ek__BackingField;

		[CompilerGenerated]
		private readonly byte[] _003CContentAsBytes_003Ek__BackingField;

		public ResponseStatusCode StatusCode
		{
			[CompilerGenerated]
			get
			{
				return _003CStatusCode_003Ek__BackingField;
			}
		}

		public int StatusCodeValue
		{
			[CompilerGenerated]
			get
			{
				return _003CStatusCodeValue_003Ek__BackingField;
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

		public string ContentAsString
		{
			[CompilerGenerated]
			get
			{
				return _003CContentAsString_003Ek__BackingField;
			}
		}

		public byte[] ContentAsBytes
		{
			[CompilerGenerated]
			get
			{
				return _003CContentAsBytes_003Ek__BackingField;
			}
		}

		public Response(int statusCode, string statusCodeDescription, string contentAsString, byte[] contentAsBytes)
		{
		}
	}
}
