using System;
using System.Runtime.CompilerServices;
using System.Text;
using Models.References.KinematicObject;
using Models.References.Vehicle;

namespace Models.Models.Triggers
{
	[System.Runtime.CompilerServices.NullableContext(1)]
	[System.Runtime.CompilerServices.Nullable(0)]
	public abstract class TriggerCondition : IEquatable<TriggerCondition>
	{
		[System.Runtime.CompilerServices.Nullable(0)]
		public class NoCondition : TriggerCondition, IEquatable<NoCondition>
		{
			[CompilerGenerated]
			protected override Type EqualityContract
			{
				[CompilerGenerated]
				get
				{
					return null;
				}
			}

			public NoCondition()
				: base(null)
			{
			}

			[CompilerGenerated]
			public override string ToString()
			{
				return null;
			}

			[CompilerGenerated]
			protected override bool PrintMembers(StringBuilder builder)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public static bool operator !=(NoCondition left, NoCondition right)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public static bool operator ==(NoCondition left, NoCondition right)
			{
				return false;
			}

			[CompilerGenerated]
			public override int GetHashCode()
			{
				return 0;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public override bool Equals(object obj)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public sealed override bool Equals(TriggerCondition other)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public virtual bool Equals(NoCondition other)
			{
				return false;
			}

			[CompilerGenerated]
			protected NoCondition(NoCondition original)
				: base(null)
			{
			}
		}

		[System.Runtime.CompilerServices.NullableContext(0)]
		public class AndCondition : TriggerCondition, IEquatable<AndCondition>
		{
			[System.Runtime.CompilerServices.Nullable(1)]
			[CompilerGenerated]
			protected override Type EqualityContract
			{
				[System.Runtime.CompilerServices.NullableContext(1)]
				[CompilerGenerated]
				get
				{
					return null;
				}
			}

			public TriggerCondition[] Conditions { get; set; }

			public AndCondition(TriggerCondition[] Conditions)
				: base(null)
			{
			}

			[System.Runtime.CompilerServices.NullableContext(1)]
			[CompilerGenerated]
			public override string ToString()
			{
				return null;
			}

			[System.Runtime.CompilerServices.NullableContext(1)]
			[CompilerGenerated]
			protected override bool PrintMembers(StringBuilder builder)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public static bool operator !=(AndCondition left, AndCondition right)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public static bool operator ==(AndCondition left, AndCondition right)
			{
				return false;
			}

			[CompilerGenerated]
			public override int GetHashCode()
			{
				return 0;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public override bool Equals(object obj)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public sealed override bool Equals(TriggerCondition other)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public virtual bool Equals(AndCondition other)
			{
				return false;
			}

			[CompilerGenerated]
			protected AndCondition([System.Runtime.CompilerServices.Nullable(1)] AndCondition original)
				: base(null)
			{
			}

			[CompilerGenerated]
			public void Deconstruct(out TriggerCondition[] Conditions)
			{
				Conditions = null;
			}
		}

		[System.Runtime.CompilerServices.NullableContext(0)]
		public class KinematicObjectsControllerState : TriggerCondition, IEquatable<KinematicObjectsControllerState>
		{
			[System.Runtime.CompilerServices.Nullable(1)]
			[CompilerGenerated]
			protected override Type EqualityContract
			{
				[System.Runtime.CompilerServices.NullableContext(1)]
				[CompilerGenerated]
				get
				{
					return null;
				}
			}

			public int KinematicObjectsControllerEntityId { get; set; }

			public KinematicObjectMovementStateDescription State { get; set; }

			public KinematicObjectsControllerState(int KinematicObjectsControllerEntityId, KinematicObjectMovementStateDescription State)
				: base(null)
			{
			}

			[System.Runtime.CompilerServices.NullableContext(1)]
			[CompilerGenerated]
			public override string ToString()
			{
				return null;
			}

			[System.Runtime.CompilerServices.NullableContext(1)]
			[CompilerGenerated]
			protected override bool PrintMembers(StringBuilder builder)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public static bool operator !=(KinematicObjectsControllerState left, KinematicObjectsControllerState right)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public static bool operator ==(KinematicObjectsControllerState left, KinematicObjectsControllerState right)
			{
				return false;
			}

			[CompilerGenerated]
			public override int GetHashCode()
			{
				return 0;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public override bool Equals(object obj)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public sealed override bool Equals(TriggerCondition other)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public virtual bool Equals(KinematicObjectsControllerState other)
			{
				return false;
			}

			[CompilerGenerated]
			protected KinematicObjectsControllerState([System.Runtime.CompilerServices.Nullable(1)] KinematicObjectsControllerState original)
				: base(null)
			{
			}

			[CompilerGenerated]
			public void Deconstruct(out int KinematicObjectsControllerEntityId, out KinematicObjectMovementStateDescription State)
			{
				KinematicObjectsControllerEntityId = default(int);
				State = null;
			}
		}

		[System.Runtime.CompilerServices.Nullable(0)]
		public class KinematicObjectsControllerTransitionState : TriggerCondition, IEquatable<KinematicObjectsControllerTransitionState>
		{
			[CompilerGenerated]
			protected override Type EqualityContract
			{
				[CompilerGenerated]
				get
				{
					return null;
				}
			}

			public int KinematicObjectsControllerEntityId { get; set; }

			public bool InTransition { get; set; }

			public KinematicObjectsControllerTransitionState(int KinematicObjectsControllerEntityId, bool InTransition)
				: base(null)
			{
			}

			[CompilerGenerated]
			public override string ToString()
			{
				return null;
			}

			[CompilerGenerated]
			protected override bool PrintMembers(StringBuilder builder)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public static bool operator !=(KinematicObjectsControllerTransitionState left, KinematicObjectsControllerTransitionState right)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public static bool operator ==(KinematicObjectsControllerTransitionState left, KinematicObjectsControllerTransitionState right)
			{
				return false;
			}

			[CompilerGenerated]
			public override int GetHashCode()
			{
				return 0;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public override bool Equals(object obj)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public sealed override bool Equals(TriggerCondition other)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public virtual bool Equals(KinematicObjectsControllerTransitionState other)
			{
				return false;
			}

			[CompilerGenerated]
			protected KinematicObjectsControllerTransitionState(KinematicObjectsControllerTransitionState original)
				: base(null)
			{
			}

			[CompilerGenerated]
			public void Deconstruct(out int KinematicObjectsControllerEntityId, out bool InTransition)
			{
				KinematicObjectsControllerEntityId = default(int);
				InTransition = default(bool);
			}
		}

		[System.Runtime.CompilerServices.NullableContext(0)]
		public class KinematicObjectsControllerInTransitionToState : TriggerCondition, IEquatable<KinematicObjectsControllerInTransitionToState>
		{
			[System.Runtime.CompilerServices.Nullable(1)]
			[CompilerGenerated]
			protected override Type EqualityContract
			{
				[System.Runtime.CompilerServices.NullableContext(1)]
				[CompilerGenerated]
				get
				{
					return null;
				}
			}

			public int KinematicObjectsControllerEntityId { get; set; }

			public KinematicObjectMovementStateDescription State { get; set; }

			public KinematicObjectsControllerInTransitionToState(int KinematicObjectsControllerEntityId, KinematicObjectMovementStateDescription State)
				: base(null)
			{
			}

			[System.Runtime.CompilerServices.NullableContext(1)]
			[CompilerGenerated]
			public override string ToString()
			{
				return null;
			}

			[System.Runtime.CompilerServices.NullableContext(1)]
			[CompilerGenerated]
			protected override bool PrintMembers(StringBuilder builder)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public static bool operator !=(KinematicObjectsControllerInTransitionToState left, KinematicObjectsControllerInTransitionToState right)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public static bool operator ==(KinematicObjectsControllerInTransitionToState left, KinematicObjectsControllerInTransitionToState right)
			{
				return false;
			}

			[CompilerGenerated]
			public override int GetHashCode()
			{
				return 0;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public override bool Equals(object obj)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public sealed override bool Equals(TriggerCondition other)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public virtual bool Equals(KinematicObjectsControllerInTransitionToState other)
			{
				return false;
			}

			[CompilerGenerated]
			protected KinematicObjectsControllerInTransitionToState([System.Runtime.CompilerServices.Nullable(1)] KinematicObjectsControllerInTransitionToState original)
				: base(null)
			{
			}

			[CompilerGenerated]
			public void Deconstruct(out int KinematicObjectsControllerEntityId, out KinematicObjectMovementStateDescription State)
			{
				KinematicObjectsControllerEntityId = default(int);
				State = null;
			}
		}

		[System.Runtime.CompilerServices.NullableContext(0)]
		public class EventSourceEntityIsVehicleWithType : TriggerCondition, IEquatable<EventSourceEntityIsVehicleWithType>
		{
			[System.Runtime.CompilerServices.Nullable(1)]
			[CompilerGenerated]
			protected override Type EqualityContract
			{
				[System.Runtime.CompilerServices.NullableContext(1)]
				[CompilerGenerated]
				get
				{
					return null;
				}
			}

			public VehicleTypeDescription Type { get; set; }

			public EventSourceEntityIsVehicleWithType(VehicleTypeDescription Type)
				: base(null)
			{
			}

			[System.Runtime.CompilerServices.NullableContext(1)]
			[CompilerGenerated]
			public override string ToString()
			{
				return null;
			}

			[System.Runtime.CompilerServices.NullableContext(1)]
			[CompilerGenerated]
			protected override bool PrintMembers(StringBuilder builder)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public static bool operator !=(EventSourceEntityIsVehicleWithType left, EventSourceEntityIsVehicleWithType right)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public static bool operator ==(EventSourceEntityIsVehicleWithType left, EventSourceEntityIsVehicleWithType right)
			{
				return false;
			}

			[CompilerGenerated]
			public override int GetHashCode()
			{
				return 0;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public override bool Equals(object obj)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public sealed override bool Equals(TriggerCondition other)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public virtual bool Equals(EventSourceEntityIsVehicleWithType other)
			{
				return false;
			}

			[CompilerGenerated]
			protected EventSourceEntityIsVehicleWithType([System.Runtime.CompilerServices.Nullable(1)] EventSourceEntityIsVehicleWithType original)
				: base(null)
			{
			}

			[CompilerGenerated]
			public void Deconstruct(out VehicleTypeDescription Type)
			{
				Type = null;
			}
		}

		[CompilerGenerated]
		protected virtual Type EqualityContract
		{
			[CompilerGenerated]
			get
			{
				return null;
			}
		}

		[CompilerGenerated]
		public override string ToString()
		{
			return null;
		}

		[CompilerGenerated]
		protected virtual bool PrintMembers(StringBuilder builder)
		{
			return false;
		}

		[System.Runtime.CompilerServices.NullableContext(2)]
		[CompilerGenerated]
		public static bool operator !=(TriggerCondition left, TriggerCondition right)
		{
			return false;
		}

		[System.Runtime.CompilerServices.NullableContext(2)]
		[CompilerGenerated]
		public static bool operator ==(TriggerCondition left, TriggerCondition right)
		{
			return false;
		}

		[CompilerGenerated]
		public override int GetHashCode()
		{
			return 0;
		}

		[System.Runtime.CompilerServices.NullableContext(2)]
		[CompilerGenerated]
		public override bool Equals(object obj)
		{
			return false;
		}

		[System.Runtime.CompilerServices.NullableContext(2)]
		[CompilerGenerated]
		public virtual bool Equals(TriggerCondition other)
		{
			return false;
		}

		[CompilerGenerated]
		protected TriggerCondition(TriggerCondition original)
		{
		}

		protected TriggerCondition()
		{
		}
	}
}
