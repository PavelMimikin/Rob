using Game.Battle.Inputs;
using Game.Shared.Models.Screens;

namespace Game.Global;

public class SwitchRealmDialogModel : ScreenModel
{
	public bool IsRequestingSearchRealm;

	public RefreshRequested RefreshRequested;

	public bool IsRequestingRefreshRealms;

	public ShowResultMode ShowResultMode;

	public bool IsFriendsOnly;

	public InputModel ScheduleTooltipInputModel { get; }

	public SwitchRealmFriendsTooltipModel FriendsTooltip { get; }
}
