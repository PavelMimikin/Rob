using TMPro;
using UI;
using UnityEngine;

namespace Game.Global.Clan
{
	public class ClanCardInfoView : MonoBehaviour
	{
		[SerializeField]
		public ClanEmblemView Emblem;

		[SerializeField]
		private TextMeshProUGUI _leaderNickname;

		[field: SerializeField]
		public TextLabel<string, string> ClanName { get; private set; }

		[field: SerializeField]
		public TextLabel<int> ReputationPoints { get; private set; }

		[field: SerializeField]
		public TextLabel<int> MembersCount { get; private set; }

		[field: SerializeField]
		public TextLabel<int> ConquestObjectsCount { get; private set; }

		[field: SerializeField]
		public TextLabel<int> ConquestSectorsCount { get; private set; }

		public void SetLeader(string leaderNickname)
		{
		}
	}
}
