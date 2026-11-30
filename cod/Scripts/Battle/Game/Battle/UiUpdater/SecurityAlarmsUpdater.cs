using Core;
using Core.Updater;
using Framework.Replication.Enum;
using Models.Data;
using Models.References.Building;

namespace Game.Battle.UiUpdater
{
	public class SecurityAlarmsUpdater : IUpdater
	{
		private readonly IUpdater _updater;

		public SecurityAlarmsUpdater(ReadOnlyEnum<LocationBuildingDescription> locationBuildingDescriptions, IBattleEntitiesModel battleEntitiesModel, BattleModel battleModel, LocationSecurityAlarmsData locationSecurityAlarmData, ShooterData shooterData, IRegisterDisposable registerDisposable)
		{
		}

		public void Update()
		{
		}
	}
}
