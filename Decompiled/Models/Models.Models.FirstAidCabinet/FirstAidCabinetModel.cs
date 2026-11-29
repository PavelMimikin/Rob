using System.Collections.Generic;
using Models.Models.DescriptionModel;
using Models.Models.FirstAidCabinetDestroy;
using Models.Models.FirstAidCabinetInitialize;
using Models.Physics.PhysicsBodies;
using Models.References.FirstAidCabinet;

namespace Models.Models.FirstAidCabinet;

public class FirstAidCabinetModel
{
	public DescriptionModel<LocationFirstAidCabinetDescription> DescriptionModel { get; }

	public FirstAidCabinetInitializeModel InitializeModel { get; }

	public FirstAidCabinetDestroyModel DestroyModel { get; }

	public FirstAidCabinetDescription Description { get; set; }

	public HashSet<PhysicsBodyId> InteractIgnoreRigidBodies { get; }
}
