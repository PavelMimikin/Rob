using System.Collections.Generic;
using Models.Models.PositionModel;
using Models.Models.TransformModel;
using Models.Physics.PhysicsBodies;
using Models.References.Interact;

namespace Models.Models.InteractEntity
{
	public static class InteractEntityModelBuilder
	{
		public static IInteractEntityModel Build(InteractDescription interactDescription, IPositionModel positionModel, ITransformModel transformModel, HashSet<PhysicsBodyId> bodies, bool canChangePosition)
		{
			return null;
		}
	}
}
