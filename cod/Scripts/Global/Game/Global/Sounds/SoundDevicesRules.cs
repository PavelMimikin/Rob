using Epic.OnlineServices;
using Epic.OnlineServices.RTCAudio;

namespace Game.Global.Sounds
{
	public static class SoundDevicesRules
	{
		public const int MaxDevicesCount = 32;

		public static bool TryGetEosDeviceId(RTCAudioInterface audioInterface, string deviceName, out Utf8String deviceId)
		{
			deviceId = null;
			return false;
		}

		public static bool TryGetWwiseDeviceId(string deviceName, out uint deviceId)
		{
			deviceId = default(uint);
			return false;
		}
	}
}
