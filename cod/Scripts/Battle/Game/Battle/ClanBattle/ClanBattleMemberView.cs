using TMPro;
using UI;
using UnityEngine;
using UnityEngine.Localization;
using Utils.UiState;

namespace Game.Battle.ClanBattle
{
	public class ClanBattleMemberView : MonoBehaviour
	{
		[SerializeField]
		private TextMeshProUGUI _nickname;

		[SerializeField]
		[EnumInfo(typeof(ClanCharacterStatus))]
		private EnumStateElement<ClanCharacterStatus> _characterStatus;

		[SerializeField]
		[EnumInfo(typeof(ClanNicknameStatus))]
		private EnumStateElement<ClanNicknameStatus> _nicknameColor;

		[SerializeField]
		private TextMeshProUGUI _rankPictogram;

		private string _oldPictogram;

		private string _oldNickname;

		private LocalizedString _oldRankIcon;

		[field: SerializeField]
		public CompositeButtonView Kick { get; private set; }

		public void SetNickname(string rankPictogram, string nickname)
		{
		}

		public void SetNicknameStatus(ClanNicknameStatus status)
		{
		}

		public void SetStatus(ClanCharacterStatus statusIndex)
		{
		}
	}
}
