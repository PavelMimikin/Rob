using System.Runtime.CompilerServices;
using Game.Battle.Inputs;
using Game.Shared.Models.Screens;

namespace Game.Global
{
	public class SwitchRealmDialogModel : ScreenModel
	{
		public bool IsRequestingSearchRealm;

		public RefreshRequested RefreshRequested;

		public bool IsRequestingRefreshRealms;

		public ShowResultMode ShowResultMode;

		public bool IsFriendsOnly;

		[CompilerGenerated]
		private readonly InputModel _003CScheduleTooltipInputModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly SwitchRealmFriendsTooltipModel _003CFriendsTooltip_003Ek__BackingField;

		public InputModel ScheduleTooltipInputModel
		{
			[CompilerGenerated]
			get
			{
				return _003CScheduleTooltipInputModel_003Ek__BackingField;
			}
		}

		public SwitchRealmFriendsTooltipModel FriendsTooltip
		{
			[CompilerGenerated]
			get
			{
				return _003CFriendsTooltip_003Ek__BackingField;
			}
		}
	}
}
