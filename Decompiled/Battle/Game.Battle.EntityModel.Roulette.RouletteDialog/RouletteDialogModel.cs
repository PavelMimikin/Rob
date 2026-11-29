using Game.Shared.Models.Screens;
using JetBrains.Annotations;
using Models.References.Roulette;

namespace Game.Battle.EntityModel.Roulette.RouletteDialog;

public class RouletteDialogModel : ScreenModel
{
	public RouletteBetDescription HoverBet { get; set; }

	public (RouletteBetDescription betDescription, bool isAddBet) ClickedBet { get; set; }

	[CanBeNull]
	public RouletteChipDescription SelectedChip { get; set; }

	public RouletteEntityModel RouletteEntityModel { get; private set; }

	public void Open(RouletteEntityModel rouletteEntityModel)
	{
	}
}
