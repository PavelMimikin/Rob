using Framework.Replication.Data;
using Models.References;
using Models.References.Location;

namespace Models.Replication.EntityDataBuilder
{
	public class LocationReplicationGroupEntityDataBuilder : IEntityDataBuilder
	{
		private readonly ComputedLocationDescription _computedLocation;

		private readonly BattleModeDescription _battleMode;

		public LocationReplicationGroupEntityDataBuilder(ComputedLocationDescription computedLocation, BattleModeDescription battleMode)
		{
		}

		public IData Build(int id)
		{
			return null;
		}
	}
}
