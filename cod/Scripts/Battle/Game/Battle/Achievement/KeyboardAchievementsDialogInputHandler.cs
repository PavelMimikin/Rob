using System;
using System.Runtime.CompilerServices;
using Core.Updater;
using Game.Global;
using Game.Global.SkinCenter;
using Game.Global.UI.Map;
using Inputs;

namespace Game.Battle.Achievement
{
	public class KeyboardAchievementsDialogInputHandler : IInputHandler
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

		public KeyboardAchievementsDialogInputHandler(GlobalModel globalModel, AchievementsDialogModel dialogModel, SkinCenterModel skinCenterModel, InputActions inputActions, MapViewDescription zoomViewDescription, AchievementsDialogView view, AchievementSticker[] stickers)
		{
		}
	}
}
