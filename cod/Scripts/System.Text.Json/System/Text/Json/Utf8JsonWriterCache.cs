namespace System.Text.Json
{
	internal static class Utf8JsonWriterCache
	{
		private sealed class ThreadLocalState
		{
			public readonly PooledByteBufferWriter BufferWriter;

			public readonly Utf8JsonWriter Writer;

			public int RentedWriters;
		}

		[ThreadStatic]
		private static ThreadLocalState t_threadLocalState;

		public static Utf8JsonWriter RentWriterAndBuffer(JsonSerializerOptions options, out PooledByteBufferWriter bufferWriter)
		{
			bufferWriter = null;
			return null;
		}

		public static Utf8JsonWriter RentWriterAndBuffer(JsonWriterOptions options, int defaultBufferSize, out PooledByteBufferWriter bufferWriter)
		{
			bufferWriter = null;
			return null;
		}

		public static void ReturnWriterAndBuffer(Utf8JsonWriter writer, PooledByteBufferWriter bufferWriter)
		{
		}
	}
}
