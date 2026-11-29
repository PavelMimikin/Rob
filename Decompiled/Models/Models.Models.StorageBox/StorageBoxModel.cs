using System.Collections.Generic;
using Models.Data.Settlement.Storage;
using Models.Models.BreachStateEntity;
using Models.Models.DescriptionModel;
using Models.Models.InteractableObjectOpened;
using Models.Models.PrimitiveModel;
using Models.Models.StorageBoxDestroy;
using Models.Models.StorageBoxInitialize;
using Models.Physics.PhysicsBodies;
using Models.References.Storage;

namespace Models.Models.StorageBox;

public class StorageBoxModel
{
	public InteractableObjectOpenedModel StorageBoxOpenedModel { get; }

	public StorageSlotDescription SlotDescription { get; }

	public DescriptionModel<LocationStorageDescription> DescriptionModel { get; }

	public StorageBoxInitializeModel InitializeModel { get; }

	public StorageBoxDestroyModel DestroyModel { get; }

	public IPrimitiveModel<bool> IsEmpty { get; }

	public BreachStateEntityModel BreachStateEntityModel { get; }

	public HashSet<PhysicsBodyId> InteractIgnoreRigidBodies { get; }

	public StorageBoxModel(StorageSlotDescription slotDescription, StorageBoxData data)
	{
	}
}
