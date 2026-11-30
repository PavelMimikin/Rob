using TMPro;
using UI;
using UnityEngine;

namespace Game.Global.Clan.ClanDialog
{
	public class ClanLogLineView : MonoBehaviour
	{
		[SerializeField]
		private TextMeshProUGUI _description;

		[field: SerializeField]
		public DateView Date { get; private set; }

		public void Set(string description)
		{
		}
	}
}
