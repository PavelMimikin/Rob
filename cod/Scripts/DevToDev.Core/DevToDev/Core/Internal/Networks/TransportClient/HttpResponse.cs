using System.Runtime.CompilerServices;

namespace DevToDev.Core.Internal.Networks.TransportClient
{
	internal class HttpResponse
	{
		[CompilerGenerated]
		private readonly int _003CStatusCode_003Ek__BackingField;

		[CompilerGenerated]
		private readonly string _003CReasonPhrase_003Ek__BackingField;

		[CompilerGenerated]
		private readonly string _003CContentAsString_003Ek__BackingField;

		[CompilerGenerated]
		private readonly byte[] _003CContentAsBytes_003Ek__BackingField;

		public int StatusCode
		{
			[CompilerGenerated]
			get
			{
				return _003CStatusCode_003Ek__BackingField;
			}
		}

		public string ReasonPhrase
		{
			[CompilerGenerated]
			get
			{
				return _003CReasonPhrase_003Ek__BackingField;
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

		public HttpResponse(int statusCode, string reasonPhrase, string contentAsString, byte[] contentAsBytes)
		{
		}
	}
}
