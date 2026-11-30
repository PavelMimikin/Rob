using TMPro;
using UI;
using UnityEngine;

namespace Game.Global.Clan.ClanDialog
{
	public class ClanRequestLineView : MonoBehaviour
	{
		[SerializeField]
		private TextMeshProUGUI _nickname;

		[SerializeField]
		private TextLabel<int> _reputationPoints;

		[field: SerializeField]
		public TimeStatusView TimeStatus { get; private set; }

		[field: SerializeField]
		public CompositeButtonView Accept { get; private set; }

		[field: SerializeField]
		public CompositeButtonView Decline { get; private set; }

		public void SetDescription(string nickname, int points)
		{
		}
	}
}
