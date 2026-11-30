using System.Text.RegularExpressions;

namespace Game.Global.Hardware
{
	public static class HardwareCheckRules
	{
		private const int _microsoftBasicRenderVendorId = 5140;

		private const string _intelVendor = "GenuineIntel";

		private const string _raptorLakeIdentifier = "Family 6 Model 183 ";

		private static readonly Regex _intelDesktopCore13Or14;

		public static HardwareIssue FindIssue(HardwareInfo info, HardwareRequirementsDescription requirements)
		{
			return HardwareIssue.None;
		}

		public static bool CanContinue(HardwareIssue issue)
		{
			return false;
		}

		private static bool HasOutdatedIntelMicrocode(HardwareInfo info, HardwareRequirementsDescription requirements)
		{
			return false;
		}
	}
}
