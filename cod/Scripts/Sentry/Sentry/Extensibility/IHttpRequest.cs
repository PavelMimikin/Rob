using System.Collections.Generic;
using System.IO;
using System.Runtime.CompilerServices;

namespace Sentry.Extensibility
{
	[NullableContext(2)]
	public interface IHttpRequest
	{
		long? ContentLength { get; }

		string ContentType { get; }

		Stream Body { get; }

		[Nullable(new byte[] { 2, 0, 1, 1, 1 })]
		IEnumerable<KeyValuePair<string, IEnumerable<string>>> Form { get; }
	}
}
