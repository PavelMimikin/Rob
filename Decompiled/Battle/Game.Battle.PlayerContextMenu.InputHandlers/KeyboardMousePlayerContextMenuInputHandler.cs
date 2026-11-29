using Core.Updater;
using Game.Battle.Emotion.Updaters;
using Game.Battle.PlayerContextMenu.View;
using Inputs;

namespace Game.Battle.PlayerContextMenu.InputHandlers;

public class KeyboardMousePlayerContextMenuInputHandler : IInputHandler
{
	public (InputMask, IUpdater)[] Handlers { get; }

	public InputHandlerPriority Priority => InputHandlerPriority.Common;

	public KeyboardMousePlayerContextMenuInputHandler(InputActions.BattleActions inputActionsBattle, KeyboardPlayerContextMenuView playerContextMenuView, PlayerContextMenuActions playerContextMenuActions, SectorInputModel sectorInputModel)
	{
	}
}
