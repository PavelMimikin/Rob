using System;
using System.ComponentModel;
using System.IO;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Threading.Tasks;

namespace CommunityToolkit.HighPerformance;

public static class StreamExtensions
{
	[Obsolete("This API is only available for binary compatibility, but Stream.ReadAsync should be used instead.")]
	[EditorBrowsable(EditorBrowsableState.Never)]
	public static ValueTask<int> ReadAsync(this Stream stream, Memory<byte> buffer, CancellationToken cancellationToken = default(CancellationToken))
	{
		return default;
	}

	[Obsolete("This API is only available for binary compatibility, but Stream.WriteAsync should be used instead.")]
	[EditorBrowsable(EditorBrowsableState.Never)]
	public static ValueTask WriteAsync(this Stream stream, ReadOnlyMemory<byte> buffer, CancellationToken cancellationToken = default(CancellationToken))
	{
		return default;
	}

	[Obsolete("This API is only available for binary compatibility, but Stream.Read should be used instead.")]
	[EditorBrowsable(EditorBrowsableState.Never)]
	public static int Read(this Stream stream, Span<byte> buffer)
	{
		return 0;
	}

	[Obsolete("This API is only available for binary compatibility, but Stream.Write should be used instead.")]
	[EditorBrowsable(EditorBrowsableState.Never)]
	public static void Write(this Stream stream, ReadOnlySpan<byte> buffer)
	{
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static T Read<T>(this Stream stream) where T : struct
	{
		return default;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static void Write<T>(this Stream stream, in T value) where T : struct
	{
	}

	private static void ThrowEndOfStreamException()
	{
	}
}
