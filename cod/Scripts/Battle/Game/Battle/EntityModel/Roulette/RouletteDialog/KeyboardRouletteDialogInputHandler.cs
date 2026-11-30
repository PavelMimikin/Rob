using System;
using System.Runtime.CompilerServices;
using Core.Updater;
using Game.Global;
using Game.UI;
using Inputs;
using Models.References.Roulette;
using Network.Connections;
using UI.NumberSuffix;

namespace Game.Battle.EntityModel.Roulette.RouletteDialog
{
	public class KeyboardRouletteDialogInputHandler : IInputHandler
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

		public KeyboardRouletteDialogInputHandler(RouletteDialogModel dialogModel, BattleModel battleModel, GlobalModel globalModel, InputActions inputActions, IRoomConnections roomConnections, RouletteDialogView view, RouletteView rouletteView, ClickableItemsModel<RouletteChipDescription> selectionClickableItemsModel, BattleScreenContent battleScreenContent, NumberSuffixViewDescriptions numberSuffixViewDescriptions)
		{
		}
	}
}
