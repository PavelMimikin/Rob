namespace DevToDev.Core.Internal.Backends;

internal sealed class Identifiers
{
	public string ApplicationId { get; }

	public string DeviceId { get; }

	public string PreviousDeviceId { get; }

	public string CrossPlatformId { get; }

	public string PreviousCrossPlatformId { get; }

	public long BackendDeviceId { get; }

	public long BackendCrossPlatformId { get; }

	public long DevtodevIdTimestamp { get; }

	public string PlatformKey { get; }

	public Identifiers(string applicationId, string deviceId, string previousDeviceId = null, string crossPlatformId = null, string previousCrossPlatformId = null, string platformKey = null, long backendDeviceId = 0L, long backendCrossPlatformId = 0L, long devtodevIdTimestamp = 0L)
	{
	}
}
