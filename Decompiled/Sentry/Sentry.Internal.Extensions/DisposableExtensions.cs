using System;
using System.Collections.Generic;

namespace Sentry.Internal.Extensions;

internal static class DisposableExtensions
{
	public static void DisposeAll(this IEnumerable<IDisposable> disposables)
	{
	}
}
