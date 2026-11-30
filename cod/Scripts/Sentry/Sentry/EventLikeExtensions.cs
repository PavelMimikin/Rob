using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace Sentry
{
	[NullableContext(1)]
	[Nullable(0)]
	[EditorBrowsable(EditorBrowsableState.Never)]
	public static class EventLikeExtensions
	{
		public static void AddBreadcrumb(this IEventLike eventLike, string message, [Nullable(2)] string category, [Nullable(2)] string type, [Nullable(new byte[] { 0, 1, 1 })] ValueTuple<string, string>? dataPair = null, BreadcrumbLevel level = BreadcrumbLevel.Info)
		{
		}

		public static void AddBreadcrumb(this IEventLike eventLike, string message, [Nullable(2)] string category = null, [Nullable(2)] string type = null, [Nullable(new byte[] { 2, 1, 1 })] IReadOnlyDictionary<string, string> data = null, BreadcrumbLevel level = BreadcrumbLevel.Info)
		{
		}

		[EditorBrowsable(EditorBrowsableState.Never)]
		public static void AddBreadcrumb(this IEventLike eventLike, DateTimeOffset? timestamp, string message, [Nullable(2)] string category = null, [Nullable(2)] string type = null, [Nullable(new byte[] { 2, 1, 1 })] IReadOnlyDictionary<string, string> data = null, BreadcrumbLevel level = BreadcrumbLevel.Info)
		{
		}

		public static bool HasUser(this IEventLike eventLike)
		{
			return false;
		}

		public static void SetFingerprint(this IEventLike eventLike, IEnumerable<string> fingerprint)
		{
		}

		public static void SetFingerprint(this IEventLike eventLike, params string[] fingerprint)
		{
		}
	}
}
