using System.Collections.Generic;
using Models.Data.Settlement.Shelving;
using Models.Models.BreachStateEntity;
using Models.Models.CargoInventory;
using Models.Models.DescriptionModel;
using Models.Models.InteractableObjectOpened;
using Models.Models.ShelvingDestroy;
using Models.Models.ShelvingInitialize;
using Models.Physics.PhysicsBodies;
using Models.References.Shelving;

namespace Models.Models.Shelving;

public class ShelvingModel
{
	public InteractableObjectOpenedModel ShelvingOpenedModel { get; }

	public DescriptionModel<LocationShelvingDescription> DescriptionModel { get; }

	public CargoInventoryModel CargoInventoryModel { get; }

	public ShelvingInitializeModel InitializeModel { get; }

	public ShelvingDestroyModel DestroyModel { get; }

	public HashSet<PhysicsBodyId> InteractIgnoreRigidBodies { get; }

	public BreachStateEntityModel BreachStateEntityModel { get; }

	public ShelvingModel(ShelvingData data)
	{
	}
}
