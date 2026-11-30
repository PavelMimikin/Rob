using UI;
using UnityEngine;
using Utils.UiState;

namespace Game.Global.Clan.ClanSettings
{
	public class ClanCellEmblemView : MonoBehaviour
	{
		[SerializeField]
		private StateGroup _selectState;

		[field: SerializeField]
		public CompositeButtonView Button { get; private set; }

		[field: SerializeField]
		public ClanEmblemView Emblem { get; private set; }

		public void SetSelect(bool selected)
		{
		}
	}
}
