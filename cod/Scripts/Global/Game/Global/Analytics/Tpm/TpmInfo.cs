using System.Runtime.CompilerServices;

namespace Game.Global.Analytics.Tpm
{
	public sealed class TpmInfo
	{
		public static readonly TpmInfo Unknown;

		[CompilerGenerated]
		private readonly string _003CManufacturerId_003Ek__BackingField;

		[CompilerGenerated]
		private readonly string _003CSpecVersion_003Ek__BackingField;

		[CompilerGenerated]
		private readonly string _003CFirmwareVersion_003Ek__BackingField;

		public string ManufacturerId
		{
			[CompilerGenerated]
			get
			{
				return _003CManufacturerId_003Ek__BackingField;
			}
		}

		public string SpecVersion
		{
			[CompilerGenerated]
			get
			{
				return _003CSpecVersion_003Ek__BackingField;
			}
		}

		public string FirmwareVersion
		{
			[CompilerGenerated]
			get
			{
				return _003CFirmwareVersion_003Ek__BackingField;
			}
		}

		public TpmInfo(string manufacturerId, string specVersion, string firmwareVersion)
		{
		}
	}
}
