using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;
using System.Text.Json.Serialization.Metadata;

namespace System.Text.Json.Serialization.Converters
{
	internal abstract class ObjectWithParameterizedConstructorConverter<T> : ObjectDefaultConverter<T>
	{
		internal sealed override bool ConstructorIsParameterized
		{
			get
			{
				return false;
			}
		}

		internal sealed override bool OnTryRead(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options, [ScopedRef] ref ReadStack state, [MaybeNullWhen(false)] out T value)
		{
			value = default(T);
			return false;
		}

		protected abstract void InitializeConstructorArgumentCaches(ref ReadStack state, JsonSerializerOptions options);

		protected abstract bool ReadAndCacheConstructorArgument([ScopedRef] ref ReadStack state, ref Utf8JsonReader reader, JsonParameterInfo jsonParameterInfo);

		protected abstract object CreateObject(ref ReadStackFrame frame);

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		private void ReadConstructorArguments([ScopedRef] ref ReadStack state, ref Utf8JsonReader reader, JsonSerializerOptions options)
		{
		}

		private bool ReadConstructorArgumentsWithContinuation([ScopedRef] ref ReadStack state, ref Utf8JsonReader reader, JsonSerializerOptions options)
		{
			return false;
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		private bool HandleConstructorArgumentWithContinuation([ScopedRef] ref ReadStack state, ref Utf8JsonReader reader, JsonParameterInfo jsonParameterInfo)
		{
			return false;
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		private static bool HandlePropertyWithContinuation([ScopedRef] ref ReadStack state, ref Utf8JsonReader reader, JsonPropertyInfo jsonPropertyInfo)
		{
			return false;
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		private void BeginRead([ScopedRef] ref ReadStack state, JsonSerializerOptions options)
		{
		}

		protected static bool TryLookupConstructorParameter([ScopedRef] ReadOnlySpan<byte> unescapedPropertyName, [ScopedRef] ref ReadStack state, JsonSerializerOptions options, out JsonPropertyInfo jsonPropertyInfo, [System.Diagnostics.CodeAnalysis.NotNullWhen(true)] out JsonParameterInfo jsonParameterInfo)
		{
			jsonPropertyInfo = null;
			jsonParameterInfo = null;
			return false;
		}
	}
}
