using System.Collections.Generic;
using DevToDev.Core.External.Tools.Compression;
using DevToDev.Core.Internal.Backends.Content;
using DevToDev.Core.Internal.Networks;

namespace DevToDev.Core.Internal.Backends.RequestContents
{
	internal sealed class RequestContent : BaseRequestContent
	{
		private readonly string jsonContent;

		private readonly List<RequestHeader> headers;

		private readonly ICompressor compressor;

		public override IContentData Content
		{
			get
			{
				return null;
			}
		}

		public override string PrettyJson
		{
			get
			{
				return null;
			}
		}

		public RequestContent(string jsonContent, ICompressor compressor)
		{
		}

		public RequestContent(string jsonContent, List<RequestHeader> headers, ICompressor compressor)
		{
		}

		public override List<RequestHeader> GetHeaders()
		{
			return null;
		}
	}
}
