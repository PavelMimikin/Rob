using Core.Updater;
using Game.Global;
using Game.UI;
using Inputs;
using Models.References.Roulette;
using Network.Connections;
using UI.NumberSuffix;

namespace Game.Battle.EntityModel.Roulette.RouletteDialog;

public class KeyboardRouletteDialogInputHandler : IInputHandler
{
	public (InputMask, IUpdater)[] Handlers { get; }

	public InputHandlerPriority Priority => InputHandlerPriority.Common;

	public KeyboardRouletteDialogInputHandler(RouletteDialogModel dialogModel, BattleModel battleModel, GlobalModel globalModel, InputActions inputActions, IRoomConnections roomConnections, RouletteDialogView view, RouletteView rouletteView, ClickableItemsModel<RouletteChipDescription> selectionClickableItemsModel, BattleScreenContent battleScreenContent, NumberSuffixViewDescriptions numberSuffixViewDescriptions)
	{
	}
}
