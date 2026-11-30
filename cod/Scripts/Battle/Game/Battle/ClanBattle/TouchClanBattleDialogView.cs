using UI;
using UnityEngine;

namespace Game.Battle.ClanBattle
{
	public class TouchClanBattleDialogView : ClanBattleDialogView
	{
		[field: SerializeField]
		public ClickButtonView ButtonCloseView { get; private set; }

		public override ClickButtonView ButtonClose
		{
			get
			{
				return null;
			}
		}
	}
}
