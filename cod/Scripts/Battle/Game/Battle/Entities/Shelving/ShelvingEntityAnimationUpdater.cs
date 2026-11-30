using Core.Updater;
using Models.Models.Shelving;

namespace Game.Battle.Entities.Shelving
{
	public class ShelvingEntityAnimationUpdater : IUpdater
	{
		private readonly ShelvingEntityView _shelvingView;

		private readonly ShelvingModel _shelvingModel;

		public ShelvingEntityAnimationUpdater(ShelvingEntityView shelvingView, ShelvingModel shelvingModel)
		{
		}

		public void Update()
		{
		}

		private bool IsShelvingOpened()
		{
			return false;
		}
	}
}
