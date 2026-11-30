namespace Game.Battle.Entities.Trader.Dialog
{
	public class RecipeScrollerModel
	{
		public int RecipeIndex { get; set; }

		public int ShouldBeRefreshedCount { get; set; }

		public int AnimateBarterDoneRecipeIndex { get; set; }

		public bool IsSoundRequested { get; set; }

		public float LastScrollTs { get; set; }
	}
}
