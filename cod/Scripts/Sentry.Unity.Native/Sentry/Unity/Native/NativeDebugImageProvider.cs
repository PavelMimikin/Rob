using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Sentry.Protocol;

namespace Sentry.Unity.Native
{
	internal class NativeDebugImageProvider : INativeDebugImageProvider
	{
		[NullableContext(1)]
		public IEnumerable<DebugImage> GetDebugImages()
		{
			return null;
		}
	}
}
