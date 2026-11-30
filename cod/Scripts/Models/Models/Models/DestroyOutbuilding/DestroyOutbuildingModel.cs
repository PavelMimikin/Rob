using Models.Models.Outbuilding;
using Models.Models.PhysicsBodies;
using Models.Models.PhysicsScene;
using Models.Models.Plot;
using Models.Models.WorldEntities;
using Models.References.Builder;

namespace Models.Models.DestroyOutbuilding
{
	public class DestroyOutbuildingModel
	{
		private readonly PlotModel _plotModel;

		private readonly OutbuildingSlotDescription _outbuildingSlotDescription;

		private readonly OutbuildingModel _model;

		public DestroyOutbuildingModel(OutbuildingModel model, OutbuildingSlotDescription outbuildingSlotDescription, PlotModel plotModel)
		{
		}

		public void Destroy(WorldEntitiesModel worldEntitiesModel, PhysicsSceneModel physicsSceneModel, PhysicsBodiesModel physicsBodiesModel)
		{
		}
	}
}
