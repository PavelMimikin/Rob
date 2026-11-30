namespace DevToDev.Core.External.Tools.Compression
{
	internal interface ICompressor
	{
		byte[] Compress(byte[] byteArray, int compressionLevel);

		byte[] Decompress(byte[] byteArray);
	}
}
