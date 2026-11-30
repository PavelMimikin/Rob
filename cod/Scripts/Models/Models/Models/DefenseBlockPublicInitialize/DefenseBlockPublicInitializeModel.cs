using System.Collections.Generic;
using Models.Models.DefenseBlock;
using Models.Models.WorldEntities;
using Models.References.DefenseBlock;

namespace Models.Models.DefenseBlockPublicInitialize
{
	public class DefenseBlockPublicInitializeModel
	{
		private readonly DefenseBlockPublicModel _model;

		public DefenseBlockPublicInitializeModel(DefenseBlockPublicModel model)
		{
		}

		public void InitializePlot(WorldEntitiesModel worldEntitiesModel, LocationDefenseBlockDescription description)
		{
		}

		public void InitializeLocation(WorldEntitiesModel worldEntitiesModel, LocationDefenseBlockDescription description, IReadOnlyCollection<int> connectedEntityIds)
		{
		}

		private void InitializeCommon(WorldEntitiesModel worldEntitiesModel, LocationDefenseBlockDescription description, IReadOnlyCollection<int> connectedEntityIds)
		{
		}
	}
}
