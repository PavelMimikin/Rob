namespace DevToDev.Migration.Helpers
{
	internal interface IPacker
	{
		byte[] Pack(byte[] bs);
	}
}
