using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Core;
using Core.Updater;
using Game.Global.SkinCenter.UI.Views;
using Models.References.Emotion;
using Utils.UiState;

namespace Game.Global.UI.SkinCenter
{
	public class SkinCenterSideTabsViewUpdater : IUpdater
	{
		private readonly SkinCenterDialogModel _dialogModel;

		private readonly SkinCenterContainerView _emotionsSideTabs;

		private readonly SkinCenterContainerView _appearanceSideTabs;

		private readonly SkinCenterContainerView _clothesSideTabs;

		private readonly SkinCenterContainerView _fAppearanceSideTabs;

		private readonly SkinCenterContainerView _fClothesSideTabs;

		private readonly EnumStateElement<ScrollPositionByTabsState> _positionState;

		[TupleElementNames(new string[] { "description", "tabView" })]
		private readonly List<ValueTuple<CharacterTabDescription, ChosenTabView<IdentifiedProperty<CharacterTabDescription>>>> _characterTabs;

		[TupleElementNames(new string[] { "description", "tabView" })]
		private readonly List<ValueTuple<EmotionSlotDescription, ChosenTabView<IdentifiedProperty<EmotionSlotDescription>>>> _emotionsTabs;

		public SkinCenterSideTabsViewUpdater(SkinCenterDialogModel dialogModel, List<ChosenTabView<IdentifiedProperty<CharacterTabDescription>>> characterTabs, List<ChosenTabView<IdentifiedProperty<EmotionSlotDescription>>> emotionsTabs, SkinCenterContainerView emotionsSideTabs, SkinCenterContainerView appearanceSideTabs, SkinCenterContainerView clothesSideTabs, SkinCenterContainerView fAppearanceSideTabs, SkinCenterContainerView fClothesSideTabs, EnumStateElement<ScrollPositionByTabsState> positionState)
		{
		}

		public void Update()
		{
		}
	}
}
