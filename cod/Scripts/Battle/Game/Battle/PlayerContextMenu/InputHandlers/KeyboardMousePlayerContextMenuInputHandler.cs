using System;
using System.Runtime.CompilerServices;
using Core.Updater;
using Game.Battle.Emotion.Updaters;
using Game.Battle.PlayerContextMenu.View;
using Inputs;

namespace Game.Battle.PlayerContextMenu.InputHandlers
{
	public class KeyboardMousePlayerContextMenuInputHandler : IInputHandler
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

		public KeyboardMousePlayerContextMenuInputHandler(InputActions.BattleActions inputActionsBattle, KeyboardPlayerContextMenuView playerContextMenuView, PlayerContextMenuActions playerContextMenuActions, SectorInputModel sectorInputModel)
		{
		}
	}
}
