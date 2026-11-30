using Core.Pool;
using Core.Updater;

namespace Game.Battle.Builder
{
	public class BuilderSlotsUpdater : UpdaterPoolItem, IUpdater
	{
		private BuilderSlotsModel _builderSlotsModel;

		public BuilderSlotsUpdater Init(BuilderSlotsModel builderSlotsModel)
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
