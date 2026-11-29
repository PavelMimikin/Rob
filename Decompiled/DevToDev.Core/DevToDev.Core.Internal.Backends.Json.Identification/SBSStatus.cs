namespace DevToDev.Core.Internal.Backends.Json.Identification;

internal enum SBSStatus : long
{
	None,
	Expired,
	Refunded,
	Trial,
	New,
	Renewed,
	Reactivated,
	Upgraded,
	Downgraded
}
