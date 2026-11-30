using Core.Updater;

namespace Game
{
	public interface IServerAdapter : IUpdater
	{
		ServerConnectionContext CreateServerConnection();
	}
}
