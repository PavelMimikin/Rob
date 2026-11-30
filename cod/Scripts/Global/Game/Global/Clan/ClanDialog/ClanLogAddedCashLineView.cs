using UI;
using UnityEngine;

namespace Game.Global.Clan.ClanDialog
{
	public class ClanLogAddedCashLineView : ClanLogLineView
	{
		[SerializeField]
		private TextLabel<string, Money, string> _moneyTitle;

		public void SetTitle(string color, Money money, string text)
		{
		}
	}
}
