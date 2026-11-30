using System.Runtime.CompilerServices;

namespace System.Text.Json.Serialization
{
	[System.Runtime.CompilerServices.NullableContext(1)]
	[System.Runtime.CompilerServices.Nullable(0)]
	public abstract class ReferenceHandler
	{
		internal JsonKnownReferenceHandler HandlingStrategy;

		private static readonly ReferenceHandler Preserve;

		private static readonly ReferenceHandler IgnoreCycles;

		public abstract ReferenceResolver CreateResolver();

		internal virtual ReferenceResolver CreateResolver(bool writing)
		{
			return null;
		}
	}
}
