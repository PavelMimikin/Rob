using System.Collections.Generic;
using DevToDev.Core.Internal.Backends.Content;

namespace DevToDev.Core.Internal.Networks
{
	internal abstract class BaseRequestContent
	{
		public string ContentUuid { get; set; }

		public abstract IContentData Content { get; }

		public abstract string PrettyJson { get; }

		public abstract List<RequestHeader> GetHeaders();
	}
}
