using System.Collections.Generic;
using Game.Global.LandOwnership.Settlement;
using UI;
using UnityEngine;
using Utils.UiState;

namespace Game.Global.LandOwnership
{
	public class LandOwnershipDialogView : MonoBehaviour
	{
		[SerializeField]
		private StateGroup _containersState;

		[field: SerializeField]
		public CompositeButtonView CloseButton { get; private set; }

		[field: SerializeField]
		public List<TabView<LandOwnershipTabs>> Tabs { get; private set; }

		[field: SerializeField]
		public LandOwnershipSettlementView LandOwnershipSettlementView { get; private set; }

		public void SetTabActive(LandOwnershipTabs tab)
		{
		}
	}
}
