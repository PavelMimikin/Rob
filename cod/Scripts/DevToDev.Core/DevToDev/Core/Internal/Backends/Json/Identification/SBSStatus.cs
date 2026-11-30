namespace DevToDev.Core.Internal.Backends.Json.Identification
{
	internal enum SBSStatus : long
	{
		None = 0L,
		Expired = 1L,
		Refunded = 2L,
		Trial = 3L,
		New = 4L,
		Renewed = 5L,
		Reactivated = 6L,
		Upgraded = 7L,
		Downgraded = 8L
	}
}
