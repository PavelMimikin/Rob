using System.Collections.Generic;
using Sentry.Protocol;

namespace Sentry.Unity;

public interface INativeDebugImageProvider
{
	IEnumerable<DebugImage> GetDebugImages();
}
