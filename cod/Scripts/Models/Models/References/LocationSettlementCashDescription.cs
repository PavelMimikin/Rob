using System.Collections.Generic;
using System.Numerics;
using System.Runtime.CompilerServices;
using Models.Physics.PhysicsBodies;
using Models.References.Interact;
using References.Attributes;

namespace Models.References
{
	[BinarySerializable]
	public class LocationSettlementCashDescription
	{
		[CompilerGenerated]
		private readonly int _003CEntityId_003Ek__BackingField;

		[CompilerGenerated]
		private readonly int _003CTaxEntityId_003Ek__BackingField;

		[CompilerGenerated]
		private readonly int _003CConquestEntityId_003Ek__BackingField;

		[CompilerGenerated]
		private readonly Vector3 _003CCashPoint_003Ek__BackingField;

		[CompilerGenerated]
		private readonly Vector3 _003CTaxPoint_003Ek__BackingField;

		[CompilerGenerated]
		private readonly Vector3 _003CConquestPoint_003Ek__BackingField;

		[CompilerGenerated]
		private readonly HashSet<PhysicsBodyId> _003CInteractIgnoreStaticBodies_003Ek__BackingField;

		[CompilerGenerated]
		private readonly HashSet<PhysicsBodyId> _003CTaxInteractIgnoreStaticBodies_003Ek__BackingField;

		[CompilerGenerated]
		private readonly HashSet<PhysicsBodyId> _003CConquestInteractIgnoreStaticBodies_003Ek__BackingField;

		[CompilerGenerated]
		private readonly InteractDescription _003CTaxInteractDescription_003Ek__BackingField;

		[CompilerGenerated]
		private readonly InteractDescription _003CConquestInteractDescription_003Ek__BackingField;

		[CompilerGenerated]
		private readonly InteractDescription _003CCashInteractDescription_003Ek__BackingField;

		public int EntityId
		{
			[CompilerGenerated]
			get
			{
				return _003CEntityId_003Ek__BackingField;
			}
		}

		public int TaxEntityId
		{
			[CompilerGenerated]
			get
			{
				return _003CTaxEntityId_003Ek__BackingField;
			}
		}

		public int ConquestEntityId
		{
			[CompilerGenerated]
			get
			{
				return _003CConquestEntityId_003Ek__BackingField;
			}
		}

		public Vector3 CashPoint
		{
			[CompilerGenerated]
			get
			{
				return _003CCashPoint_003Ek__BackingField;
			}
		}

		public Vector3 TaxPoint
		{
			[CompilerGenerated]
			get
			{
				return _003CTaxPoint_003Ek__BackingField;
			}
		}

		public Vector3 ConquestPoint
		{
			[CompilerGenerated]
			get
			{
				return _003CConquestPoint_003Ek__BackingField;
			}
		}

		public HashSet<PhysicsBodyId> InteractIgnoreStaticBodies
		{
			[CompilerGenerated]
			get
			{
				return _003CInteractIgnoreStaticBodies_003Ek__BackingField;
			}
		}

		public HashSet<PhysicsBodyId> TaxInteractIgnoreStaticBodies
		{
			[CompilerGenerated]
			get
			{
				return _003CTaxInteractIgnoreStaticBodies_003Ek__BackingField;
			}
		}

		public HashSet<PhysicsBodyId> ConquestInteractIgnoreStaticBodies
		{
			[CompilerGenerated]
			get
			{
				return _003CConquestInteractIgnoreStaticBodies_003Ek__BackingField;
			}
		}

		public InteractDescription TaxInteractDescription
		{
			[CompilerGenerated]
			get
			{
				return _003CTaxInteractDescription_003Ek__BackingField;
			}
		}

		public InteractDescription ConquestInteractDescription
		{
			[CompilerGenerated]
			get
			{
				return _003CConquestInteractDescription_003Ek__BackingField;
			}
		}

		public InteractDescription CashInteractDescription
		{
			[CompilerGenerated]
			get
			{
				return _003CCashInteractDescription_003Ek__BackingField;
			}
		}

		public LocationSettlementCashDescription(int entityId, int taxEntityId, int conquestEntityId, Vector3 cashPoint, Vector3 taxPoint, Vector3 conquestPoint, HashSet<PhysicsBodyId> interactIgnoreStaticBodies, HashSet<PhysicsBodyId> taxInteractIgnoreStaticBodies, HashSet<PhysicsBodyId> conquestInteractIgnoreStaticBodies, InteractDescription taxInteractDescription, InteractDescription conquestInteractDescription, InteractDescription cashInteractDescription)
		{
		}
	}
}
