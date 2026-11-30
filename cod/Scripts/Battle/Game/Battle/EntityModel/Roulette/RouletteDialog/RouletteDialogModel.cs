using System;
using System.Runtime.CompilerServices;
using Game.Shared.Models.Screens;
using JetBrains.Annotations;
using Models.References.Roulette;

namespace Game.Battle.EntityModel.Roulette.RouletteDialog
{
	public class RouletteDialogModel : ScreenModel
	{
		public RouletteBetDescription HoverBet { get; set; }

		[TupleElementNames(new string[] { "betDescription", "isAddBet" })]
		[field: TupleElementNames(new string[] { "betDescription", "isAddBet" })]
		public ValueTuple<RouletteBetDescription, bool> ClickedBet
		{
			get; [param: TupleElementNames(new string[] { "betDescription", "isAddBet" })]
			set;
		}

		[CanBeNull]
		public RouletteChipDescription SelectedChip { get; set; }

		public RouletteEntityModel RouletteEntityModel { get; private set; }

		public void Open(RouletteEntityModel rouletteEntityModel)
		{
		}
	}
}
