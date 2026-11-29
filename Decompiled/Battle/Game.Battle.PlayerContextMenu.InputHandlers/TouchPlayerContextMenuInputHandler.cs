using Core.Updater;
using Game.Battle.Emotion.Updaters;
using Game.Battle.PlayerContextMenu.View;
using Game.Shared.Models.Screens;
using Inputs;

namespace Game.Battle.PlayerContextMenu.InputHandlers;

public class TouchPlayerContextMenuInputHandler : IInputHandler
{
	public (InputMask, IUpdater)[] Handlers { get; }

	public InputHandlerPriority Priority => InputHandlerPriority.Common;

	public TouchPlayerContextMenuInputHandler(IScreenModel playerContextMenuModel, TouchPlayerContextMenuView playerContextMenuView, PlayerContextMenuActions playerContextMenuActions, SectorInputModel sectorInputModel)
	{
	}
}
