using DevToDev.Core.External.Tools.Compression;
using DevToDev.Core.External.Tools.Encryption;

namespace DevToDev.Core.Internal.Backends.Content
{
	internal class ContentData : IContentData
	{
		private const int COMPRESSION_LEVEL = 4;

		private const string CONTENT_ZSTD_TYPE_HEADER = "application/zstd";

		private const string CONTENT_JSON_TYPE_HEADER = "application/json";

		private const string CONTENT_ENCRYPTED_TYPE_HEADER = "application/json";

		private ICompressor compressor;

		private IEncryptor encryptor;

		private string contentType;

		private byte[] data;

		private string exceptionMessage;

		public string ContentType
		{
			get
			{
				return null;
			}
		}

		public byte[] Data
		{
			get
			{
				return null;
			}
		}

		public ContentData(ICompressor compressor, byte[] data)
		{
		}

		public IContentData GetCompressedContent()
		{
			return null;
		}

		public IContentData GetEncryptedContent()
		{
			return null;
		}

		public string GetExceptionMessage()
		{
			return null;
		}
	}
}
