namespace Sentry.Internal;

internal enum BatchBufferAddStatus : byte
{
	AddedFirst,
	Added,
	AddedLast,
	IgnoredCapacityExceeded,
	IgnoredIsFlushing,
	IgnoredIsDisposed
}
