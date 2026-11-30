using UI;
using UnityEngine;

namespace Game.Global.Clan.ClanInvitePopup
{
	public class ClanInvitePopupView : MonoBehaviour
	{
		[SerializeField]
		private TextLabel<string> _description;

		[SerializeField]
		private TextLabel<int> _reputationPoints;

		[SerializeField]
		private SlicedFilledImage _progressRect;

		private string _nickname;

		private int _points;

		[field: SerializeField]
		public ClickButtonView AcceptButtonView { get; private set; }

		[field: SerializeField]
		public ClickButtonView DeclineButtonView { get; private set; }

		[field: SerializeField]
		public TextLabel<string, string> ClanName { get; private set; }

		[field: SerializeField]
		public ClanEmblemView Emblem { get; private set; }

		public void SetProgress(float val)
		{
		}

		public void SetReputationPoints(int points)
		{
		}

		public void SetNickname(string nickname)
		{
		}
	}
}
