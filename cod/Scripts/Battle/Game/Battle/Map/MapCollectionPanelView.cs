using System;
using UI;
using UnityEngine;
using Utils.UiState;

namespace Game.Battle.Map
{
	[Serializable]
	public class MapCollectionPanelView
	{
		public enum CollectionPanelState
		{
			CompletelyHidden = 0,
			Collapsed = 1,
			ShouldBeUnlockedHint = 2,
			Available = 3
		}

		[SerializeField]
		[EnumInfo(typeof(CollectionPanelState))]
		private EnumStateElement<CollectionPanelState> _collectionPanelState;

		[field: SerializeField]
		public MapCollectionContentView CollectionView { get; private set; }

		[field: SerializeField]
		public ClickButtonView ToggleCollectionVisibilityButton { get; private set; }

		public void SetCollectionState(CollectionPanelState state)
		{
		}
	}
}
