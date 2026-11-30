using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Sentry.Protocol;

namespace Sentry.Unity
{
	[NullableContext(1)]
	public interface INativeDebugImageProvider
	{
		IEnumerable<DebugImage> GetDebugImages();
	}
}
