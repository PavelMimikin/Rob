using Core.Updater;
using Game.Global;
using Game.Global.SkinCenter;
using Game.Global.UI.Map;
using Inputs;

namespace Game.Battle.Achievement;

public class TouchAchievementsDialogInputHandler : IInputHandler
{
	public (InputMask, IUpdater)[] Handlers { get; }

	public InputHandlerPriority Priority => InputHandlerPriority.Common;

	public TouchAchievementsDialogInputHandler(GlobalModel globalModel, AchievementsDialogModel dialogModel, SkinCenterModel skinCenterModel, InputActions inputActions, MapViewDescription zoomViewDescription, AchievementsDialogView view, AchievementSticker[] stickers)
	{
	}
}
