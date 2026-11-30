using UI;
using UnityEngine;

namespace Game.Battle.Ui
{
	public class PerformanceInfoView : MonoBehaviour
	{
		[field: SerializeField]
		public GameObject FpsPanel { get; private set; }

		[field: SerializeField]
		public TextLabel<int> Fps { get; private set; }

		[field: SerializeField]
		public GameObject PingPanel { get; private set; }

		[field: SerializeField]
		public TextLabel<long> Ping { get; private set; }

		[field: SerializeField]
		public GameObject PacketsPanel { get; private set; }

		[field: SerializeField]
		public TextLabel<int> PacketLoss { get; private set; }
	}
}
