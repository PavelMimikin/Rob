using Network.Connection;

namespace Network.Connections
{
	public interface IRoomConnections
	{
		IRoomConnection User { get; }

		IRoomConnection RegionUser { get; }

		IRoomConnection Battle { get; }
	}
}
