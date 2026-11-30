using UI;
using UnityEngine;

namespace Game.Global.Clan.ClanDialog
{
	public class ClanLogSimpleLineView : ClanLogLineView
	{
		[SerializeField]
		private TextLabel<string, string, string> _title;

		public void SetTitle(string color, string mainText, string text)
		{
		}
	}
}
