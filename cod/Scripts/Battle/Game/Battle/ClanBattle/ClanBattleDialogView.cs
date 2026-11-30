using UI;
using UnityEngine;

namespace Game.Battle.ClanBattle
{
	public abstract class ClanBattleDialogView : MonoBehaviour
	{
		[field: SerializeField]
		public ClickButtonView ButtonLeaveGvG { get; private set; }

		[field: SerializeField]
		public ClanBattleTeamView MyTeamView { get; private set; }

		[field: SerializeField]
		public ClanBattleTeamView EnemyTeamView { get; private set; }

		public abstract ClickButtonView ButtonClose { get; }
	}
}
