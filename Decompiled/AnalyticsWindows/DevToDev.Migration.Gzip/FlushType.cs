namespace DevToDev.Migration.Gzip;

internal enum FlushType
{
	None,
	Partial,
	Sync,
	Full,
	Finish
}
