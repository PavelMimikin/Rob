using UnityEngine;

namespace Game.Battle.KillLogs
{
	public class KillLogsView : MonoBehaviour
	{
		[field: SerializeField]
		public RectTransform Content { get; private set; }

		[field: SerializeField]
		public float DelayBetweenLogs { get; private set; }

		[field: SerializeField]
		public int MaxKillLogs { get; private set; }
	}
}
