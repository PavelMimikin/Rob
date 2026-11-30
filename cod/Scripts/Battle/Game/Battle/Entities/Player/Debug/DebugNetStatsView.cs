using UnityEngine;

namespace Game.Battle.Entities.Player.Debug
{
	public class DebugNetStatsView : MonoBehaviour
	{
		[SerializeField]
		private GameObject _gameObject;

		[DebugGUIPrint]
		public bool ConnectionActive;

		[DebugGUIPrint]
		public float Mtu;

		[DebugGUIPrint]
		public float PacketLoss;

		[DebugGUIPrint]
		public float RawRtt;

		[DebugGUIPrint]
		public float Rtt;

		[DebugGUIPrint]
		public float Shift;

		[DebugGUIPrint]
		public float InterpolationTime;

		[DebugGUIPrint]
		public float PlayerAheadOfServerTime;

		[DebugGUIPrint]
		public float UpdateTimeBufferAverage;

		[DebugGUIPrint]
		public float InputTimeBufferAverage;

		[DebugGUIPrint]
		public float UpdateTimeBufferSize;

		[DebugGUIPrint]
		public float InputTimeBufferSize;

		[DebugGUIPrint]
		public float PacketsSent;

		[DebugGUIPrint]
		public float PacketsLost;

		[DebugGUIPrint]
		public float IncomingDataTotal;

		[DebugGUIPrint]
		public float OutgoingDataTotal;

		[DebugGUIPrint]
		public float ExtrapolationsCount;

		[DebugGUIPrint]
		public string TickIndexRollback;

		[DebugGUIPrint]
		public int LastInitPacketSize;

		[DebugGUIPrint]
		public float AverageDiffPacketSize;

		[DebugGUIPrint]
		public int NotificationPacketRate;

		[DebugGUIPrint]
		public float AverageNotificationPacketSize;

		[DebugGUIPrint]
		public int WholePacketsRate;

		private bool _isEnabled;

		private void Start()
		{
		}

		public void SetEnabled(bool value)
		{
		}
	}
}
