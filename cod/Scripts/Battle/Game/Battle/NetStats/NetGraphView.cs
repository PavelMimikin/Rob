using System.Diagnostics;
using Game.Battle.NetStats.StatsGraph;
using UnityEngine;

namespace Game.Battle.NetStats
{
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

		public InterpolationStatsGraphView InterpolationStatsGraphView
		{
			get
			{
				return null;
			}
		}

		public InputsStatsGraphView InputsStatsGraphView
		{
			get
			{
				return null;
			}
		}

		public PacketStatsGraphView PacketStatsGraphView
		{
			get
			{
				return null;
			}
		}

		public ConnectionStatsGraphView ConnectionStatsGraphView
		{
			get
			{
				return null;
			}
		}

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
}
