using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Models.Models.ArchitectTableDestroy;
using Models.Models.ArchitectTableInitialize;
using Models.Physics.PhysicsBodies;
using Models.References.Plot;

namespace Models.Models.ArchitectTable
{
	public class ArchitectTableModel
	{
		[CompilerGenerated]
		private readonly ArchitectTableDescription _003CDescription_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ArchitectTableInitializeModel _003CInitializeModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ArchitectTableDestroyModel _003CDestroyModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly HashSet<PhysicsBodyId> _003CInteractIgnoreRigidBodies_003Ek__BackingField;

		public int Id
		{
			get
			{
				return 0;
			}
		}

		public ArchitectTableDescription Description
		{
			[CompilerGenerated]
			get
			{
				return _003CDescription_003Ek__BackingField;
			}
		}

		public ArchitectTableInitializeModel InitializeModel
		{
			[CompilerGenerated]
			get
			{
				return _003CInitializeModel_003Ek__BackingField;
			}
		}

		public ArchitectTableDestroyModel DestroyModel
		{
			[CompilerGenerated]
			get
			{
				return _003CDestroyModel_003Ek__BackingField;
			}
		}

		public HashSet<PhysicsBodyId> InteractIgnoreRigidBodies
		{
			[CompilerGenerated]
			get
			{
				return _003CInteractIgnoreRigidBodies_003Ek__BackingField;
			}
		}

		public ArchitectTableModel(ArchitectTableDescription description)
		{
		}
	}
}
