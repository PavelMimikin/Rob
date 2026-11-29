using Game.Battle.Inputs;
using Game.UI;

namespace Game.Global.BattlePass;

public class SkinCenterBattlePassModel
{
	public bool IsDragging { get; set; }

	public float DragOffset { get; set; }

	public bool IsScrolling { get; set; }

	public ClickableItemsModel<BattlePassRewardId> RewardButtons { get; }

	public ClickableItemsModel<BattlePassRewardId> BannerRewardButtons { get; }

	public ClickableItemsModel<BattlePassRewardId> BannerMoreRewardsButtons { get; }

	public ClickableItemsModel<int> PageIndicatorButtons { get; }

	public InputModel RepeatableRewardTooltipInput { get; }

	public InputModel MainRewardTooltipInput { get; }

	public InputModel BannerMainRewardTooltipInput { get; }

	public InputModel CosmeticTooltipInput { get; }
}
