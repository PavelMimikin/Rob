using Game.Global.Clan;
using TMPro;
using UI;
using UnityEngine;
using UnityEngine.Localization;
using Utils.UiState;

namespace Game.Battle.ClanBattle
{
	public class ClanBattleTeamView : MonoBehaviour
	{
		[SerializeField]
		private ClanEmblemView _emblem;

		[SerializeField]
		private TextLabel<string, string> _clanName;

		[SerializeField]
		private StateElementBase _teamStatus;

		[SerializeField]
		private TextMeshProUGUI _memberCount;

		[SerializeField]
		private GameObject _emptyListPanel;

		[SerializeField]
		private GameObject _undefinedListPanel;

		[SerializeField]
		private LocalizedString _undefinedMembersCount;

		private int? _oldCount;

		private int _oldCapacity;

		[field: SerializeField]
		public Transform MembersContainer { get; private set; }

		public void SetClanInfo(string clanName, string clanTag, Sprite emblemSprite, bool isTeamAttacker)
		{
		}

		public void SetMemberCount(int? count, int maxCapacity)
		{
		}

		public void ShowEmptyList(bool value)
		{
		}

		public void ShowUndefinedList()
		{
		}
	}
}
