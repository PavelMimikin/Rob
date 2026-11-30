using System.Runtime.CompilerServices;
using Game.Battle.Inputs;
using Game.UI;

namespace Game.Global.BattlePass
{
	public class SkinCenterBattlePassModel
	{
		[CompilerGenerated]
		private readonly ClickableItemsModel<BattlePassRewardId> _003CRewardButtons_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ClickableItemsModel<BattlePassRewardId> _003CBannerRewardButtons_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ClickableItemsModel<BattlePassRewardId> _003CBannerMoreRewardsButtons_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ClickableItemsModel<int> _003CPageIndicatorButtons_003Ek__BackingField;

		[CompilerGenerated]
		private readonly InputModel _003CRepeatableRewardTooltipInput_003Ek__BackingField;

		[CompilerGenerated]
		private readonly InputModel _003CMainRewardTooltipInput_003Ek__BackingField;

		[CompilerGenerated]
		private readonly InputModel _003CBannerMainRewardTooltipInput_003Ek__BackingField;

		[CompilerGenerated]
		private readonly InputModel _003CCosmeticTooltipInput_003Ek__BackingField;

		public bool IsDragging { get; set; }

		public float DragOffset { get; set; }

		public bool IsScrolling { get; set; }

		public ClickableItemsModel<BattlePassRewardId> RewardButtons
		{
			[CompilerGenerated]
			get
			{
				return _003CRewardButtons_003Ek__BackingField;
			}
		}

		public ClickableItemsModel<BattlePassRewardId> BannerRewardButtons
		{
			[CompilerGenerated]
			get
			{
				return _003CBannerRewardButtons_003Ek__BackingField;
			}
		}

		public ClickableItemsModel<BattlePassRewardId> BannerMoreRewardsButtons
		{
			[CompilerGenerated]
			get
			{
				return _003CBannerMoreRewardsButtons_003Ek__BackingField;
			}
		}

		public ClickableItemsModel<int> PageIndicatorButtons
		{
			[CompilerGenerated]
			get
			{
				return _003CPageIndicatorButtons_003Ek__BackingField;
			}
		}

		public InputModel RepeatableRewardTooltipInput
		{
			[CompilerGenerated]
			get
			{
				return _003CRepeatableRewardTooltipInput_003Ek__BackingField;
			}
		}

		public InputModel MainRewardTooltipInput
		{
			[CompilerGenerated]
			get
			{
				return _003CMainRewardTooltipInput_003Ek__BackingField;
			}
		}

		public InputModel BannerMainRewardTooltipInput
		{
			[CompilerGenerated]
			get
			{
				return _003CBannerMainRewardTooltipInput_003Ek__BackingField;
			}
		}

		public InputModel CosmeticTooltipInput
		{
			[CompilerGenerated]
			get
			{
				return _003CCosmeticTooltipInput_003Ek__BackingField;
			}
		}
	}
}
