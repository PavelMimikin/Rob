using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Game.Battle.Entities.Trader.Dialog;
using Game.Global.UI;
using Models.References.Roulette;
using UI;
using UnityEngine;

namespace Game.Battle.Entities.Roulette.RouletteBarter
{
	public class RouletteBarterModel
	{
		[CompilerGenerated]
		private readonly RecipeScrollerModel _003CScroller_003Ek__BackingField;

		[CompilerGenerated]
		private readonly PointerButtonsItemModel _003CItemsForTooltipModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly List<RectTransform> _003CRecipeRectTransforms_003Ek__BackingField;

		[CompilerGenerated]
		private readonly List<PointerButtonView> _003CViews_003Ek__BackingField;

		public RecipeScrollerModel Scroller
		{
			[CompilerGenerated]
			get
			{
				return _003CScroller_003Ek__BackingField;
			}
		}

		public PointerButtonsItemModel ItemsForTooltipModel
		{
			[CompilerGenerated]
			get
			{
				return _003CItemsForTooltipModel_003Ek__BackingField;
			}
		}

		public List<RectTransform> RecipeRectTransforms
		{
			[CompilerGenerated]
			get
			{
				return _003CRecipeRectTransforms_003Ek__BackingField;
			}
		}

		public List<PointerButtonView> Views
		{
			[CompilerGenerated]
			get
			{
				return _003CViews_003Ek__BackingField;
			}
		}

		public int RecipeCount
		{
			get
			{
				return 0;
			}
		}

		public RouletteChipDescription GetSelectedChipDescription()
		{
			return null;
		}

		public RouletteChipDescription GetChipByIndex(int index)
		{
			return null;
		}
	}
}
