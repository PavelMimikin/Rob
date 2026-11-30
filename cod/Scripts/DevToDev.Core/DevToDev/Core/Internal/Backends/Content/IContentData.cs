namespace DevToDev.Core.Internal.Backends.Content
{
	internal interface IContentData
	{
		string ContentType { get; }

		byte[] Data { get; }

		string GetExceptionMessage();

		IContentData GetCompressedContent();

		IContentData GetEncryptedContent();
	}
}
