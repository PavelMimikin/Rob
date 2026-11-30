using Game.Global.SkinCenter.UI.Views;
using UI;
using UnityEngine;
using Utils.UiState;

namespace Game.Global.UI.SkinCenter
{
	public class SkinCenterArrowsView : SkinCenterContainerView
	{
		public enum PlacementState
		{
			Default = 0,
			Centered = 1
		}

		[SerializeField]
		private StateGroup _state;

		[SerializeField]
		private GameObject[] _pages;

		private int _count;

		[field: SerializeField]
		public CompositeButtonView ArrowRight { get; private set; }

		[field: SerializeField]
		public CompositeButtonView ArrowLeft { get; private set; }

		[field: SerializeField]
		public EnumStateElement<PlacementState> Placement { get; private set; }

		public void SetIndex(int index)
		{
		}

		public void SetCount(int count)
		{
		}
	}
}
