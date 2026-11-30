using Core;
using Core.Updater;
using Models.Data;
using Models.Data.Marks;

namespace Game.Battle.UiUpdater
{
	public class CallsMarkersUpdaters : IUpdater
	{
		private readonly IUpdater _updater;

		public CallsMarkersUpdaters(IBattleEntitiesModel battleEntitiesModel, BattleModel battleModel, MarksData<EntityMarkData> callMapMarkers, ShooterData shooterData, IRegisterDisposable registerDisposable)
		{
		}

		public void Update()
		{
		}
	}
}
