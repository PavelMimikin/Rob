using Epic.OnlineServices.AntiCheatClient;
using Epic.OnlineServices.Connect;
using Epic.OnlineServices.Platform;
using Epic.OnlineServices.RTC;
using Epic.OnlineServices.RTCAudio;
using Epic.OnlineServices.RTCData;

namespace Game.Global.EpicOnlineServices
{
	public class EosPlatformInterfaces
	{
		public PlatformInterface Instance { get; private set; }

		public ConnectInterface ConnectInterface { get; private set; }

		public AntiCheatClientInterface AnticheatInterface { get; private set; }

		public RTCInterface RtcInterface { get; private set; }

		public RTCDataInterface RtcDataInterface { get; private set; }

		public RTCAudioInterface AudioInterface { get; private set; }

		public void Set(PlatformInterface platformInterface)
		{
		}
	}
}
