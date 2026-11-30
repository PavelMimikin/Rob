using System;
using System.ComponentModel;
using System.IO;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using System.Threading.Tasks;

namespace CommunityToolkit.HighPerformance
{
	public static class StreamExtensions
	{
		[Obsolete("This API is only available for binary compatibility, but Stream.ReadAsync should be used instead.")]
		[EditorBrowsable(EditorBrowsableState.Never)]
		public static ValueTask<int> ReadAsync([Nullable(1)] this Stream stream, Memory<byte> buffer, CancellationToken cancellationToken = default(CancellationToken))
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			return default(ValueTask<int>);
		}

		[Obsolete("This API is only available for binary compatibility, but Stream.WriteAsync should be used instead.")]
		[EditorBrowsable(EditorBrowsableState.Never)]
		public static ValueTask WriteAsync([Nullable(1)] this Stream stream, ReadOnlyMemory<byte> buffer, CancellationToken cancellationToken = default(CancellationToken))
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			return default(ValueTask);
		}

		[Obsolete("This API is only available for binary compatibility, but Stream.Read should be used instead.")]
		[EditorBrowsable(EditorBrowsableState.Never)]
		public static int Read([Nullable(1)] this Stream stream, Span<byte> buffer)
		{
			return 0;
		}

		[Obsolete("This API is only available for binary compatibility, but Stream.Write should be used instead.")]
		[EditorBrowsable(EditorBrowsableState.Never)]
		public static void Write([Nullable(1)] this Stream stream, ReadOnlySpan<byte> buffer)
		{
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static T Read<T>([Nullable(1)] this Stream stream) where T : struct
		{
			return default(T);
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static void Write<T>([Nullable(1)] this Stream stream, [In][IsReadOnly] ref T value) where T : struct
		{
		}

		private static void ThrowEndOfStreamException()
		{
		}
	}
}
