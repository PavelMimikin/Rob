using Core.Updater;
using Game.ReconnectScreen;
using GameStates;
using Network.Connection;
using Network.Connections;
using UnityEngine.Localization;

namespace Game.Network;

public class ReplacedConnectionUpdater : IUpdater
{
	private readonly ConnectionState _connectionState;

	private readonly (RoomConnectionInfo Info, IRoomConnection Connection)[] _connections;

	private readonly ReconnectDialogModel _reconnectDialogModel;

	private readonly LocalizedString _description;

	private bool _wasReplaced;

	public ReplacedConnectionUpdater(ConnectionState connectionState, IRoomConnections roomConnections, ReconnectDialogModel reconnectDialogModel, LocalizedString description)
	{
	}

	public void Update()
	{
	}
}
