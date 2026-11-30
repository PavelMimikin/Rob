using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace Sentry.CompilerServices
{
	public static class BuildProperties
	{
		[Nullable(new byte[] { 2, 1, 1 })]
		[field: Nullable(new byte[] { 2, 1, 1 })]
		internal static IReadOnlyDictionary<string, string> Values
		{
			get; [param: Nullable(new byte[] { 2, 1, 1 })]
			set;
		}

		[NullableContext(1)]
		public static void Initialize(Dictionary<string, string> properties)
		{
		}
	}
}
