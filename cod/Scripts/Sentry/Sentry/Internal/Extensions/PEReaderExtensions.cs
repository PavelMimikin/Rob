using System.Reflection.PortableExecutable;
using System.Runtime.CompilerServices;

namespace Sentry.Internal.Extensions
{
	[NullableContext(1)]
	[Nullable(0)]
	internal static class PEReaderExtensions
	{
		public static PEDebugImageData TryGetPEDebugImageData(this System.Reflection.PortableExecutable.PEReader peReader)
		{
			return null;
		}

		private static PEDebugImageData GetPEDebugImageData(this System.Reflection.PortableExecutable.PEReader peReader)
		{
			return null;
		}
	}
}
