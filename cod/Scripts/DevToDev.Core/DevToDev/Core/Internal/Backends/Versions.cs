namespace DevToDev.Core.Internal.Backends
{
	internal sealed class Versions
	{
		public string SdkVersion { get; set; }

		public long SdkCodeVersion { get; set; }

		public string AppVersion { get; set; }

		public long? ExcludeVersion { get; set; }

		public string ApplicationBuildVersion { get; set; }

		public long? SbsConfigVersion { get; set; }

		public long? ExperimentsVersion { get; set; }

		public long? RemoteVersion { get; set; }
	}
}
