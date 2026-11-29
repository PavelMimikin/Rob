using System.Reflection.PortableExecutable;

namespace Sentry.Internal.Extensions;

internal static class PEReaderExtensions
{
	public static PEDebugImageData TryGetPEDebugImageData(this PEReader peReader)
	{
		return null;
	}

	private static PEDebugImageData GetPEDebugImageData(this PEReader peReader)
	{
		return null;
	}
}
