namespace Game.Global.Analytics.Tpm
{
	public static class TpmEkProbeStage
	{
		public const string Platform = "platform";

		public const string ReadWindowsVersion = "read_windows_version";

		public const string ReadTpmInfo = "read_tpm_info";

		public const string OpenProvider = "open_provider";

		public const string ReadEkCertificate = "read_ek_certificate";

		public const string EnumerateCertificates = "enumerate_certificates";

		public const string OpenTbs = "open_tbs";

		public const string ReadNv = "read_nv";

		public const string ReadIntermediateCertificates = "read_intermediate_certificates";

		public const string Completed = "completed";
	}
}
