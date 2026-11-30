using TMPro;
using UI;
using UnityEngine;
using UnityEngine.Localization;

namespace Game.Battle.ClanBattle
{
	public class ClanBattleTeamsProgressView : MonoBehaviour
	{
		[SerializeField]
		private BarView _myTeamBar;

		[SerializeField]
		private BarView _enemyTeamBar;

		[SerializeField]
		private TextMeshProUGUI _myTeamCount;

		[SerializeField]
		private TextMeshProUGUI _enemyTeamCount;

		[SerializeField]
		private LocalizedString _undefinedMembersCount;

		private int _myTeamCap;

		private int _enemyTeamCap;

		private int _myCount;

		private int? _enemyCount;

		public void SetMax(int myTeamCap, int enemyTeamCap)
		{
		}

		public void SetMyTeam(int count)
		{
		}

		public void SetEnemyTeam(int? count)
		{
		}
	}
}
