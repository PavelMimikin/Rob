using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Models.Models.DescriptionModel;
using Models.Models.FirstAidCabinetDestroy;
using Models.Models.FirstAidCabinetInitialize;
using Models.Physics.PhysicsBodies;
using Models.References.FirstAidCabinet;

namespace Models.Models.FirstAidCabinet
{
	public class FirstAidCabinetModel
	{
		[CompilerGenerated]
		private readonly DescriptionModel<LocationFirstAidCabinetDescription> _003CDescriptionModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly FirstAidCabinetInitializeModel _003CInitializeModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly FirstAidCabinetDestroyModel _003CDestroyModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly HashSet<PhysicsBodyId> _003CInteractIgnoreRigidBodies_003Ek__BackingField;

		public DescriptionModel<LocationFirstAidCabinetDescription> DescriptionModel
		{
			[CompilerGenerated]
			get
			{
				return _003CDescriptionModel_003Ek__BackingField;
			}
		}

		public FirstAidCabinetInitializeModel InitializeModel
		{
			[CompilerGenerated]
			get
			{
				return _003CInitializeModel_003Ek__BackingField;
			}
		}

		public FirstAidCabinetDestroyModel DestroyModel
		{
			[CompilerGenerated]
			get
			{
				return _003CDestroyModel_003Ek__BackingField;
			}
		}

		public FirstAidCabinetDescription Description { get; set; }

		public HashSet<PhysicsBodyId> InteractIgnoreRigidBodies
		{
			[CompilerGenerated]
			get
			{
				return _003CInteractIgnoreRigidBodies_003Ek__BackingField;
			}
		}
	}
}
