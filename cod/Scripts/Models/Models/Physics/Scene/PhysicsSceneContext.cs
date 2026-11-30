using System.Runtime.CompilerServices;
using Models.Physics.BVHTree;
using Models.Physics.BroadPhase.BroadPhaseContacts;
using Models.Physics.PhysicsInertiaTensorCalculator;
using Models.Physics.PhysicsOverlaps;
using Models.Physics.PhysicsRaycaster;
using Models.Physics.RegularGrid;
using Models.References.Physics;

namespace Models.Physics.Scene
{
	public class PhysicsSceneContext
	{
		[CompilerGenerated]
		private readonly PhysicsSceneSettingsDescription _003CSettings_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IBVHTree _003CBvhTree_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPhysicsRegularGrid _003CRegularGrid_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IBroadPhaseContacts _003CBroadPhaseContacts_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPhysicsRaycaster _003CRaycaster_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPhysicsOverlaps _003COverlaps_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPhysicsInertiaTensorCalculator _003CInertiaTensorCalculator_003Ek__BackingField;

		[CompilerGenerated]
		private readonly float _003CPhysicsTickDeltaTime_003Ek__BackingField;

		public PhysicsSceneSettingsDescription Settings
		{
			[CompilerGenerated]
			get
			{
				return _003CSettings_003Ek__BackingField;
			}
		}

		public IBVHTree BvhTree
		{
			[CompilerGenerated]
			get
			{
				return _003CBvhTree_003Ek__BackingField;
			}
		}

		public IPhysicsRegularGrid RegularGrid
		{
			[CompilerGenerated]
			get
			{
				return _003CRegularGrid_003Ek__BackingField;
			}
		}

		public IBroadPhaseContacts BroadPhaseContacts
		{
			[CompilerGenerated]
			get
			{
				return _003CBroadPhaseContacts_003Ek__BackingField;
			}
		}

		public IPhysicsRaycaster Raycaster
		{
			[CompilerGenerated]
			get
			{
				return _003CRaycaster_003Ek__BackingField;
			}
		}

		public IPhysicsOverlaps Overlaps
		{
			[CompilerGenerated]
			get
			{
				return _003COverlaps_003Ek__BackingField;
			}
		}

		public IPhysicsInertiaTensorCalculator InertiaTensorCalculator
		{
			[CompilerGenerated]
			get
			{
				return _003CInertiaTensorCalculator_003Ek__BackingField;
			}
		}

		public float PhysicsTickDeltaTime
		{
			[CompilerGenerated]
			get
			{
				return _003CPhysicsTickDeltaTime_003Ek__BackingField;
			}
		}

		public PhysicsSceneContext(PhysicsSceneSettingsDescription settings, IBVHTree bvhTree, IBroadPhaseContacts broadPhaseContacts, float physicsTickDeltaTime, IPhysicsRaycaster raycaster, IPhysicsInertiaTensorCalculator inertiaTensorCalculator, IPhysicsRegularGrid regularGrid, IPhysicsOverlaps overlaps)
		{
		}
	}
}
