using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace Sentry.Internal.Extensions
{
	internal static class DisposableExtensions
	{
		[NullableContext(1)]
		public static void DisposeAll(this IEnumerable<IDisposable> disposables)
		{
		}
	}
}
