namespace DevToDev.Migration.Gzip;

internal enum BlockState
{
	NeedMore,
	BlockDone,
	FinishStarted,
	FinishDone
}
