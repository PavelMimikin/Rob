using System.Collections.Generic;
using Models.Models.DefenseBlock;
using Models.Models.WorldEntities;

namespace Models.Models.DefenseBlockPublicDestroy
{
	public class DefenseBlockPublicDestroyModel
	{
		private readonly DefenseBlockPublicModel _model;

		public DefenseBlockPublicDestroyModel(DefenseBlockPublicModel model)
		{
		}

		public void DestroyPlot(WorldEntitiesModel worldEntitiesModel)
		{
		}

		public void DestroyLocation(WorldEntitiesModel worldEntitiesModel, IReadOnlyCollection<int> connectedEntityIds)
		{
		}

		private void DestroyCommon(WorldEntitiesModel worldEntitiesModel, IReadOnlyCollection<int> connectedEntityIds)
		{
		}
	}
}
