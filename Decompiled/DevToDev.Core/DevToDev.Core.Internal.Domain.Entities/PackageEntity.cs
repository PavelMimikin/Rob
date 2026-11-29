using DevToDev.Core.Internal.Backends;
using Newtonsoft.Json.Linq;

namespace DevToDev.Core.Internal.Domain.Entities;

internal sealed class PackageEntity
{
	public readonly string Uuid;

	public string Language { get; }

	public string ApplicationVersion { get; }

	public string ApplicationBuildVersion { get; }

	public string SdkVersion { get; }

	public long SdkCodeVersion { get; }

	public string Bundle { get; }

	public string PlatformKey { get; }

	public string Engine { get; }

	public JObject[] EventJsons { get; }

	public PackageEntity(string language, string applicationVersion, string applicationBuildVersion, string sdkVersion, long sdkCodeVersion, string bundle, string platformKey, string engine, JObject[] eventJsons)
	{
	}

	public Package ToPackage()
	{
		return null;
	}

	public JObject ToJson()
	{
		return null;
	}
}
