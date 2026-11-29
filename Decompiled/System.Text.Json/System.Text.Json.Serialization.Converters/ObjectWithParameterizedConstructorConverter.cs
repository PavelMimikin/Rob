using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;
using System.Text.Json.Serialization.Metadata;

namespace System.Text.Json.Serialization.Converters;

internal abstract class ObjectWithParameterizedConstructorConverter<T> : ObjectDefaultConverter<T>
{
	internal sealed override bool ConstructorIsParameterized => false;

	internal sealed override bool OnTryRead(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options, scoped ref ReadStack state, [MaybeNullWhen(false)] out T value)
	{
		value = default;
		return false;
	}

	protected abstract void InitializeConstructorArgumentCaches(ref ReadStack state, JsonSerializerOptions options);

	protected abstract bool ReadAndCacheConstructorArgument(scoped ref ReadStack state, ref Utf8JsonReader reader, JsonParameterInfo jsonParameterInfo);

	protected abstract object CreateObject(ref ReadStackFrame frame);

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	private void ReadConstructorArguments(scoped ref ReadStack state, ref Utf8JsonReader reader, JsonSerializerOptions options)
	{
	}

	private bool ReadConstructorArgumentsWithContinuation(scoped ref ReadStack state, ref Utf8JsonReader reader, JsonSerializerOptions options)
	{
		return false;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	private bool HandleConstructorArgumentWithContinuation(scoped ref ReadStack state, ref Utf8JsonReader reader, JsonParameterInfo jsonParameterInfo)
	{
		return false;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	private static bool HandlePropertyWithContinuation(scoped ref ReadStack state, ref Utf8JsonReader reader, JsonPropertyInfo jsonPropertyInfo)
	{
		return false;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	private void BeginRead(scoped ref ReadStack state, JsonSerializerOptions options)
	{
	}

	protected static bool TryLookupConstructorParameter(scoped ReadOnlySpan<byte> unescapedPropertyName, scoped ref ReadStack state, JsonSerializerOptions options, out JsonPropertyInfo jsonPropertyInfo, [NotNullWhen(true)] out JsonParameterInfo jsonParameterInfo)
	{
		jsonPropertyInfo = null;
		jsonParameterInfo = null;
		return false;
	}
}
