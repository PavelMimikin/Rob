using System;
using System.Runtime.CompilerServices;
using Core.Updater;
using Game.Battle.VendorTree.Models;
using Game.Battle.VendorTree.Views;
using Game.Global;
using Game.Global.UI;
using Game.Shared.Models;
using Game.UI;
using Inputs;
using Models.Models.UnlockedVendorTreeNodes;
using Models.References.VendorTree;
using Network.Connection;

namespace Game.Battle.VendorTree
{
	public class KeyboardMouseVendorTreeDialogInputHandler : IInputHandler
	{
		[CompilerGenerated]
		private readonly ValueTuple<InputMask, IUpdater>[] _003CHandlers_003Ek__BackingField;

		public ValueTuple<InputMask, IUpdater>[] Handlers
		{
			[CompilerGenerated]
			get
			{
				return _003CHandlers_003Ek__BackingField;
			}
		}

		public InputHandlerPriority Priority
		{
			get
			{
				return InputHandlerPriority.Common;
			}
		}

		public KeyboardMouseVendorTreeDialogInputHandler(VendorTreeDialogModel model, GlobalModel globalModel, BattleUISoundModel battleUiSoundModel, IRoomConnection roomConnection, BattleModel battleModel, PointerButtonsItemModel itemsForTooltipModel, UnlockedVendorTreeNodesModel unlockedVendorTreeNodes, InputActions inputActions, ClickableItemsModel<VendorTreeNodeDescription> clickableItemsModel, BattleScreenContent battleScreenContent, VendorTreeSettingsViewDescription settingsViewDescription, VendorTreeDialogView view, VendorTreeTooltipView tooltipView)
		{
		}
	}
}
