using System.Diagnostics;
using Game.Battle.NetStats.StatsGraph;
using UnityEngine;

namespace Game.Battle.NetStats;

public class NetGraphView : MonoBehaviour
{
	[SerializeField]
	private GameObject _gameObject;

	[SerializeField]
	private InterpolationStatsGraphView _interpolationStatsGraphView;

	[SerializeField]
	private InputsStatsGraphView _inputsStatsGraphView;

	[SerializeField]
	private PacketStatsGraphView _packetStatsGraphView;

	[SerializeField]
	private ConnectionStatsGraphView _connectionStatsGraphView;

	[SerializeField]
	private GameObject _packetStats;

	private bool? _isEnabled;

	public InterpolationStatsGraphView InterpolationStatsGraphView => null;

	public InputsStatsGraphView InputsStatsGraphView => null;

	public PacketStatsGraphView PacketStatsGraphView => null;

	public ConnectionStatsGraphView ConnectionStatsGraphView => null;

	private void Start()
	{
	}

	public void SetEnabled(bool value)
	{
	}

	[Conditional("DEVELOP")]
	public void ShowPacketStats()
	{
	}
}
