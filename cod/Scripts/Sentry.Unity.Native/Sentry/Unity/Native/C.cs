using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Sentry.Protocol;

namespace Sentry.Unity.Native
{
	[NullableContext(1)]
	[Nullable(0)]
	internal static class C
	{
		[StructLayout(LayoutKind.Explicit)]
		[NullableContext(0)]
		internal struct sentry_value_t
		{
			[FieldOffset(0)]
			internal ulong _bits;

			[FieldOffset(0)]
			internal double _double;
		}

		private const string SentryLib = "sentry";

		internal static readonly Lazy<IEnumerable<DebugImage>> DebugImages;

		internal static void SetValueIfNotNull(sentry_value_t obj, string key, [Nullable(2)] string value)
		{
		}

		internal static void SetValueIfNotNull(sentry_value_t obj, string key, int? value)
		{
		}

		internal static void SetValueIfNotNull(sentry_value_t obj, string key, bool? value)
		{
		}

		internal static void SetValueIfNotNull(sentry_value_t obj, string key, double? value)
		{
		}

		internal static void SetValueIfNotNull(sentry_value_t obj, string key, long? value)
		{
		}

		internal static sentry_value_t? GetValueOrNul(sentry_value_t obj, string key)
		{
			return null;
		}

		internal static string GetValueString(sentry_value_t obj, string key)
		{
			return null;
		}

		internal static int? GetValueInt(sentry_value_t obj, string key)
		{
			return null;
		}

		internal static double? GetValueDouble(sentry_value_t obj, string key)
		{
			return null;
		}

		[PreserveSig]
		internal static extern sentry_value_t sentry_value_new_object();

		[PreserveSig]
		internal static extern sentry_value_t sentry_value_new_null();

		[PreserveSig]
		internal static extern sentry_value_t sentry_value_new_bool(int value);

		[PreserveSig]
		internal static extern sentry_value_t sentry_value_new_double(double value);

		[PreserveSig]
		internal static extern sentry_value_t sentry_value_new_int32(int value);

		[PreserveSig]
		internal static extern sentry_value_t sentry_value_new_string(string value);

		[PreserveSig]
		[NullableContext(2)]
		internal static extern sentry_value_t sentry_value_new_breadcrumb(string type, string message);

		[PreserveSig]
		internal static extern int sentry_value_set_by_key(sentry_value_t value, string k, sentry_value_t v);

		internal static bool IsNull(sentry_value_t value)
		{
			return false;
		}

		[PreserveSig]
		internal static extern int sentry_value_is_null(sentry_value_t value);

		[PreserveSig]
		internal static extern int sentry_value_as_int32(sentry_value_t value);

		[PreserveSig]
		internal static extern double sentry_value_as_double(sentry_value_t value);

		[PreserveSig]
		internal static extern IntPtr sentry_value_as_string(sentry_value_t value);

		[PreserveSig]
		internal static extern UIntPtr sentry_value_get_length(sentry_value_t value);

		[PreserveSig]
		internal static extern sentry_value_t sentry_value_get_by_index(sentry_value_t value, UIntPtr index);

		[PreserveSig]
		internal static extern sentry_value_t sentry_value_get_by_key(sentry_value_t value, string key);

		[PreserveSig]
		internal static extern void sentry_set_context(string key, sentry_value_t value);

		[PreserveSig]
		internal static extern void sentry_add_breadcrumb(sentry_value_t breadcrumb);

		[PreserveSig]
		internal static extern void sentry_set_tag(string key, string value);

		[PreserveSig]
		internal static extern void sentry_remove_tag(string key);

		[PreserveSig]
		internal static extern void sentry_set_user(sentry_value_t user);

		[PreserveSig]
		internal static extern void sentry_remove_user();

		[PreserveSig]
		internal static extern void sentry_set_extra(string key, sentry_value_t value);

		[PreserveSig]
		internal static extern void sentry_remove_extra(string key);

		[PreserveSig]
		internal static extern void sentry_set_trace(string traceId, string parentSpanId);

		[PreserveSig]
		internal static extern IntPtr sentry_attach_file(string path);

		[PreserveSig]
		internal static extern IntPtr sentry_attach_bytes(byte[] buf, UIntPtr buf_len, string filename);

		[PreserveSig]
		internal static extern void sentry_clear_attachments();

		private static IEnumerable<DebugImage> LoadDebugImages()
		{
			return null;
		}

		[PreserveSig]
		private static extern sentry_value_t sentry_get_modules_list();

		[PreserveSig]
		internal static extern int sentry_value_decref(sentry_value_t value);
	}
}
