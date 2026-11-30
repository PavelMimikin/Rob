using UI;
using UnityEngine;

namespace Game.Global.Clan.ClanBattleEnterDialog
{
	public class ClanBattleEnterDialogView : MonoBehaviour
	{
		[field: SerializeField]
		public CompositeButtonView Back { get; private set; }

		[field: SerializeField]
		public CompositeButtonView Cancel { get; private set; }

		[field: SerializeField]
		public CompositeButtonView Submit { get; private set; }

		[field: SerializeField]
		public ToggleStateView ToggleView { get; private set; }

		[field: SerializeField]
		public ClickButtonView BgClose { get; private set; }
	}
}
