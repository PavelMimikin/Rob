using System.Collections.Generic;
using Framework.Replication.Data.Primitive;
using Models.Models.DescriptionModel;
using Models.Models.PhysicsBodies;
using Models.Models.PhysicsScene;
using Models.Models.PlotVehicleModelAdapter;
using Models.Models.PlotVehicleTransformModel;
using Models.Physics.PhysicsBodies;
using Models.References.Plot;
using Models.Utils.Data.Colliders;

namespace Models.Models.PlotVehicleSlotCollidersModel
{
	public class PlotVehicleSlotCollidersModel<TPlotVehicleSlotDescription, TVehicleDescription> : IPlotVehicleSlotCollidersModel
	{
		private readonly DescriptionModel<LocationVehicleSlotDescription<TPlotVehicleSlotDescription>> _descriptionModel;

		private readonly IPrimitiveData<TVehicleDescription> _data;

		private readonly IPlotVehicleModelAdapter<TVehicleDescription> _adapter;

		private readonly IPlotVehicleTransformModel _transformModel;

		private readonly CollidersIdData _collidersIdData;

		private readonly HashSet<PhysicsBodyId> _bodyIdsSet;

		public HashSet<PhysicsBodyId> Bodies
		{
			get
			{
				return null;
			}
		}

		public PlotVehicleSlotCollidersModel(DescriptionModel<LocationVehicleSlotDescription<TPlotVehicleSlotDescription>> descriptionModel, IPrimitiveData<TVehicleDescription> data, IPlotVehicleModelAdapter<TVehicleDescription> adapter, IPlotVehicleTransformModel transformModel)
		{
		}

		public void Initialize(PhysicsSceneModel physicsSceneModel, PhysicsBodiesModel physicsBodiesModel)
		{
		}

		public void Destroy(PhysicsSceneModel physicsSceneModel, PhysicsBodiesModel physicsBodiesModel)
		{
		}
	}
}
