using Framework.Replication.Data.Set;
using Models.References.Building;

namespace Game.Battle
{
	public class HighlightedBuildingsModel
	{
		private readonly SetData<LocationBuildingDescription> _data;

		public HighlightedBuildingsModel(SetData<LocationBuildingDescription> data)
		{
		}

		public bool Contains(LocationBuildingDescription building)
		{
			return false;
		}
	}
}
