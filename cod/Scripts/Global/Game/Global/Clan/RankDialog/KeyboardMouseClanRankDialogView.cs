using Game.Global.UI;
using UnityEngine;

namespace Game.Global.Clan.RankDialog
{
	public class KeyboardMouseClanRankDialogView : MonoBehaviour
	{
		[field: SerializeField]
		public ClanRankDialogView View { get; private set; }

		[field: SerializeField]
		public InputTextView BackInput { get; private set; }
	}
}
