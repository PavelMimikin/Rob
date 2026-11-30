using UnityEngine;

namespace Game.Battle.Entities.Player.Debug.ReplicationBytes
{
	public class DebugReplicationPacketsBytesView : MonoBehaviour
	{
		[SerializeField]
		private bool _isEnabled;

		[SerializeField]
		private int _packetsCount;

		[SerializeField]
		private bool _resultsToLog;

		[SerializeField]
		private bool _clear;

		public bool IsEnabled
		{
			get
			{
				return false;
			}
			set
			{
			}
		}

		public int PacketsCount
		{
			get
			{
				return 0;
			}
			set
			{
			}
		}

		public bool ResultsToLogFlag
		{
			get
			{
				return false;
			}
			set
			{
			}
		}

		public bool ClearFlag
		{
			get
			{
				return false;
			}
			set
			{
			}
		}
	}
}
