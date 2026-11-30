using Game.Shared.Models.Screens;

namespace Game.Global.ServerShutdownNotifications
{
	public class ServerShutdownScreenModel : ScreenModel
	{
		public ServerShutdownTime Time { get; private set; }

		public void Open(ServerShutdownTime time)
		{
		}
	}
}
