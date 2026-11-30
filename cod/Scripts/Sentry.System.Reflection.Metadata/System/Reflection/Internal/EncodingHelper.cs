using System.Reflection.Metadata;
using System.Runtime.CompilerServices;
using System.Text;

namespace System.Reflection.Internal
{
	internal static class EncodingHelper
	{
		internal unsafe delegate string Encoding_GetString(Encoding encoding, [Nullable(0)] byte* bytes, int byteCount);

		private unsafe delegate string String_CreateStringFromEncoding(byte* bytes, int byteCount, Encoding encoding);

		public const int PooledBufferSize = 200;

		private static readonly System.Reflection.Internal.ObjectPool<byte[]> s_pool;

		private static Encoding_GetString s_getStringPlatform;

		internal static bool TestOnly_LightUpEnabled
		{
			get
			{
				return false;
			}
			set
			{
			}
		}

		[NullableContext(1)]
		public unsafe static string DecodeUtf8([Nullable(0)] byte* bytes, int byteCount, byte[] prefix, MetadataStringDecoder utf8Decoder)
		{
			return null;
		}

		private unsafe static string DecodeUtf8Prefixed(byte* bytes, int byteCount, byte[] prefix, MetadataStringDecoder utf8Decoder)
		{
			return null;
		}

		private static byte[] AcquireBuffer(int byteCount)
		{
			return null;
		}

		private static void ReleaseBuffer(byte[] buffer)
		{
		}

		[NullableContext(1)]
		public unsafe static string GetString(this Encoding encoding, [Nullable(0)] byte* bytes, int byteCount)
		{
			return null;
		}

		private unsafe static string GetStringPortable(Encoding encoding, byte* bytes, int byteCount)
		{
			return null;
		}

		private static Encoding_GetString LoadGetStringPlatform()
		{
			return null;
		}

		private unsafe static string GetStringUsingCreateStringFromEncoding(String_CreateStringFromEncoding createStringFromEncoding, byte* bytes, int byteCount, Encoding encoding)
		{
			return null;
		}
	}
}
