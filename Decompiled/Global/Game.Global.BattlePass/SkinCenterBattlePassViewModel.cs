using Game.Global.UI;
using UI;

namespace Game.Global.BattlePass;

public class SkinCenterBattlePassViewModel
{
	public PointerButtonView RepeatableRewardTooltipButton { get; set; }

	public PointerButtonView MainRewardTooltipButton { get; set; }

	public PointerButtonsItemModel RewardTooltipItems { get; }
}
