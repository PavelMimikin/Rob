using System.Runtime.CompilerServices;
using Game.Shared.Models.Screens;
using Models.References.Barter;

namespace Game.Battle.Entities.Trader.Dialog
{
	public class BarterDialogModel : ScreenModel
	{
		[CompilerGenerated]
		private readonly RecipeScrollerModel _003CScroller_003Ek__BackingField;

		public const float SoundDelay = 0.1f;

		public LocationBarterTraderDescription BarterTrader { get; private set; }

		public float CooldownEndTs { get; set; }

		public RecipeScrollerModel Scroller
		{
			[CompilerGenerated]
			get
			{
				return _003CScroller_003Ek__BackingField;
			}
		}

		public void Open(LocationBarterTraderDescription barterTraderDescription)
		{
		}
	}
}
