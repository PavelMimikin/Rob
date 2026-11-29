using Game.Shared.Models.Screens;
using Models.References.Barter;

namespace Game.Battle.Entities.Trader.Dialog;

public class BarterDialogModel : ScreenModel
{
	public const float SoundDelay = 0.1f;

	public LocationBarterTraderDescription BarterTrader { get; private set; }

	public float CooldownEndTs { get; set; }

	public RecipeScrollerModel Scroller { get; }

	public void Open(LocationBarterTraderDescription barterTraderDescription)
	{
	}
}
