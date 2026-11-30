using Game.Global.Clan;
using TMPro;
using UnityEngine;
using Utils.UiState;

namespace Game.Battle.Taxes.Dialog.Elements
{
	public class ClanOwnerPanelView : MonoBehaviour
	{
		[field: SerializeField]
		public ClanEmblemView Emblem { get; private set; }

		[field: SerializeField]
		public TextMeshProUGUI Name { get; private set; }

		[field: SerializeField]
		[field: EnumInfo(typeof(OwnerState))]
		private EnumStateElement<OwnerState> OwnerStateElement { get; set; }

		public void SetEmptyOwner()
		{
		}

		public void SetOwner(string ownerName, Sprite emblem, bool isPlayerOwner)
		{
		}
	}
}
