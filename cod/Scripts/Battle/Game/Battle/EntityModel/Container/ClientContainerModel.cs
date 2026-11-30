using System.Runtime.CompilerServices;
using Models.References.Building;

namespace Game.Battle.EntityModel.Container
{
	public class ClientContainerModel
	{
		[CompilerGenerated]
		private readonly LocationBuildingDescription _003CBuilding_003Ek__BackingField;

		public LocationBuildingDescription Building
		{
			[CompilerGenerated]
			get
			{
				return _003CBuilding_003Ek__BackingField;
			}
		}

		public ClientContainerModel(LocationBuildingDescription building)
		{
		}
	}
}
