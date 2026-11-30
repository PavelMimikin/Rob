using Core.Pool;
using Core.Updater;
using Game.Shared.Models;

namespace Game.Battle.Entities.Trader.Dialog
{
	public class BarterScrollSoundUpdater : UpdaterPoolItem, IUpdater
	{
		private GlobalUISoundModel _uiSoundModel;

		private RecipeScrollerModel _scrollerModel;

		public BarterScrollSoundUpdater Init(GlobalUISoundModel uiSoundModel, RecipeScrollerModel scrollerModel)
		{
			return null;
		}

		protected override void Dispose()
		{
		}

		protected override void OnUpdate()
		{
		}

		void IUpdater.Update()
		{
		}
	}
}
