using System.Collections.Generic;
using Game.Battle.Entities.Trader.Dialog;
using Game.Global.UI;
using Models.References.Roulette;
using UI;
using UnityEngine;

namespace Game.Battle.Entities.Roulette.RouletteBarter;

public class RouletteBarterModel
{
	public RecipeScrollerModel Scroller { get; }

	public PointerButtonsItemModel ItemsForTooltipModel { get; }

	public List<RectTransform> RecipeRectTransforms { get; }

	public List<PointerButtonView> Views { get; }

	public int RecipeCount => 0;

	public RouletteChipDescription GetSelectedChipDescription()
	{
		return null;
	}

	public RouletteChipDescription GetChipByIndex(int index)
	{
		return null;
	}
}
