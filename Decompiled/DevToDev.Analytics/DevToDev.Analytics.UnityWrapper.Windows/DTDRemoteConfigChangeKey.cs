namespace DevToDev.Analytics.UnityWrapper.Windows;

public sealed class DTDRemoteConfigChangeKey
{
	public string Key { get; }

	public DTDRemoteConfigSource Source { get; }

	internal DTDRemoteConfigChangeKey(string key, DTDRemoteConfigSource source)
	{
	}

	public override string ToString()
	{
		return null;
	}
}
