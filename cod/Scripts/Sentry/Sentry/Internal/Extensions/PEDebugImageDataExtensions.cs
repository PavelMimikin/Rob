using System;
using System.Runtime.CompilerServices;
using Sentry.Protocol;

namespace Sentry.Internal.Extensions
{
	internal static class PEDebugImageDataExtensions
	{
		[NullableContext(2)]
		internal static DebugImage ToDebugImage(this PEDebugImageData imageData, string codeFile, Guid? moduleVersionId)
		{
			return null;
		}
	}
}
