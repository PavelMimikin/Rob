using UI;
using UnityEngine;

namespace Game.Battle.ClanBattle
{
	public class KeyboardClanBattleDialogView : ClanBattleDialogView
	{
		[field: SerializeField]
		public CompositeButtonView ButtonCloseView { get; private set; }

		public override ClickButtonView ButtonClose
		{
			get
			{
				return null;
			}
		}
	}
}
