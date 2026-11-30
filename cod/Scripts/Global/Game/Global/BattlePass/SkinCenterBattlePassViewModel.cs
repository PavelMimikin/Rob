using System.Runtime.CompilerServices;
using Game.Global.UI;
using UI;

namespace Game.Global.BattlePass
{
	public class SkinCenterBattlePassViewModel
	{
		[CompilerGenerated]
		private readonly PointerButtonsItemModel _003CRewardTooltipItems_003Ek__BackingField;

		public PointerButtonView RepeatableRewardTooltipButton { get; set; }

		public PointerButtonView MainRewardTooltipButton { get; set; }

		public PointerButtonsItemModel RewardTooltipItems
		{
			[CompilerGenerated]
			get
			{
				return _003CRewardTooltipItems_003Ek__BackingField;
			}
		}
	}
}
