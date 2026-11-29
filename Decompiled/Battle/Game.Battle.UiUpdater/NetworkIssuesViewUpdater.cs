using Core.Updater;
using Game.Battle.Ui;

namespace Game.Battle.UiUpdater;

public class NetworkIssuesViewUpdater : IUpdater
{
	public enum NetworkIssueTypes
	{
		None,
		NoConnection,
		Error
	}

	private const int _pingThreshold = 185;

	private const float _packetsLossThreshold = 0.08f;

	private const float _inputLossThreshold = 0.08f;

	private readonly NetworkConnectionStatusModel _networkConnectionStatusModel;

	private readonly NetworkIssuesView _networkIssuesView;

	public NetworkIssuesViewUpdater(NetworkConnectionStatusModel networkConnectionStatusModel, NetworkIssuesView networkIssuesView)
	{
	}

	public void Update()
	{
	}
}
