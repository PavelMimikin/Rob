using System;
using System.Runtime.CompilerServices;
using System.Text;
using Models.Models.TriggerContext;
using Models.Models.Triggers;
using Models.References.KinematicObject;
using Models.References.Vehicle;
using References.Attributes;

namespace Models.References.Trigger
{
	[BinarySerializable]
	public abstract class TriggerConditionDescription : IEquatable<TriggerConditionDescription>
	{
		[System.Runtime.CompilerServices.NullableContext(1)]
		[System.Runtime.CompilerServices.Nullable(0)]
		public class NoCondition : TriggerConditionDescription, IEquatable<NoCondition>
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
			public sealed override bool Equals(TriggerConditionDescription other)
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

		public class AndCondition : TriggerConditionDescription, IEquatable<AndCondition>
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

			public TriggerConditionDescription[] Conditions { get; set; }

			public AndCondition(TriggerConditionDescription[] Conditions)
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
			public sealed override bool Equals(TriggerConditionDescription other)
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
			public void Deconstruct(out TriggerConditionDescription[] Conditions)
			{
				Conditions = null;
			}
		}

		public class KinematicObjectsControllerState : TriggerConditionDescription, IEquatable<KinematicObjectsControllerState>
		{
			[CompilerGenerated]
			private readonly int _003CKinematicObjectsControllerIndex_003Ek__BackingField;

			[CompilerGenerated]
			private readonly Func<KinematicObjectMovementStateDescription> _003CStateFunc_003Ek__BackingField;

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

			public int KinematicObjectsControllerIndex
			{
				[CompilerGenerated]
				get
				{
					return _003CKinematicObjectsControllerIndex_003Ek__BackingField;
				}
			}

			public Func<KinematicObjectMovementStateDescription> StateFunc
			{
				[CompilerGenerated]
				get
				{
					return _003CStateFunc_003Ek__BackingField;
				}
			}

			public KinematicObjectMovementStateDescription State
			{
				get
				{
					return null;
				}
			}

			public KinematicObjectsControllerState(int kinematicObjectsControllerIndex, Func<KinematicObjectMovementStateDescription> stateFunc)
				: base(null)
			{
			}

			public static KinematicObjectsControllerState New(int kinematicObjectsControllerIndex, KinematicObjectMovementStateDescription state)
			{
				return null;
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
			public sealed override bool Equals(TriggerConditionDescription other)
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
		}

		[System.Runtime.CompilerServices.NullableContext(1)]
		[System.Runtime.CompilerServices.Nullable(0)]
		public class KinematicObjectsControllerTransitionState : TriggerConditionDescription, IEquatable<KinematicObjectsControllerTransitionState>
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

			public int KinematicObjectsControllerIndex { get; set; }

			public bool InTransition { get; set; }

			public KinematicObjectsControllerTransitionState(int KinematicObjectsControllerIndex, bool InTransition)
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
			public sealed override bool Equals(TriggerConditionDescription other)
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
			public void Deconstruct(out int KinematicObjectsControllerIndex, out bool InTransition)
			{
				KinematicObjectsControllerIndex = default(int);
				InTransition = default(bool);
			}
		}

		public class KinematicObjectsControllerInTransitionToState : TriggerConditionDescription, IEquatable<KinematicObjectsControllerInTransitionToState>
		{
			[CompilerGenerated]
			private readonly int _003CKinematicObjectsControllerIndex_003Ek__BackingField;

			[CompilerGenerated]
			private readonly Func<KinematicObjectMovementStateDescription> _003CStateFunc_003Ek__BackingField;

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

			public int KinematicObjectsControllerIndex
			{
				[CompilerGenerated]
				get
				{
					return _003CKinematicObjectsControllerIndex_003Ek__BackingField;
				}
			}

			public Func<KinematicObjectMovementStateDescription> StateFunc
			{
				[CompilerGenerated]
				get
				{
					return _003CStateFunc_003Ek__BackingField;
				}
			}

			public KinematicObjectMovementStateDescription State
			{
				get
				{
					return null;
				}
			}

			public KinematicObjectsControllerInTransitionToState(int kinematicObjectsControllerIndex, Func<KinematicObjectMovementStateDescription> stateFunc)
				: base(null)
			{
			}

			public static KinematicObjectsControllerInTransitionToState New(int kinematicObjectsControllerIndex, KinematicObjectMovementStateDescription state)
			{
				return null;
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
			public sealed override bool Equals(TriggerConditionDescription other)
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
		}

		public class EventSourceEntityIsVehicleWithType : TriggerConditionDescription, IEquatable<EventSourceEntityIsVehicleWithType>
		{
			[CompilerGenerated]
			private readonly Func<VehicleTypeDescription> _003CTypeFunc_003Ek__BackingField;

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

			public Func<VehicleTypeDescription> TypeFunc
			{
				[CompilerGenerated]
				get
				{
					return _003CTypeFunc_003Ek__BackingField;
				}
			}

			public VehicleTypeDescription Type
			{
				get
				{
					return null;
				}
			}

			public EventSourceEntityIsVehicleWithType(Func<VehicleTypeDescription> typeFunc)
				: base(null)
			{
			}

			public static EventSourceEntityIsVehicleWithType New(VehicleTypeDescription type)
			{
				return null;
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
			public sealed override bool Equals(TriggerConditionDescription other)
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
		}

		[System.Runtime.CompilerServices.Nullable(1)]
		[CompilerGenerated]
		protected virtual Type EqualityContract
		{
			[System.Runtime.CompilerServices.NullableContext(1)]
			[CompilerGenerated]
			get
			{
				return null;
			}
		}

		public TriggerCondition Build(ITriggerContext context)
		{
			return null;
		}

		[System.Runtime.CompilerServices.NullableContext(1)]
		[CompilerGenerated]
		public override string ToString()
		{
			return null;
		}

		[System.Runtime.CompilerServices.NullableContext(1)]
		[CompilerGenerated]
		protected virtual bool PrintMembers(StringBuilder builder)
		{
			return false;
		}

		[System.Runtime.CompilerServices.NullableContext(2)]
		[CompilerGenerated]
		public static bool operator !=(TriggerConditionDescription left, TriggerConditionDescription right)
		{
			return false;
		}

		[System.Runtime.CompilerServices.NullableContext(2)]
		[CompilerGenerated]
		public static bool operator ==(TriggerConditionDescription left, TriggerConditionDescription right)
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
		public virtual bool Equals(TriggerConditionDescription other)
		{
			return false;
		}

		[CompilerGenerated]
		protected TriggerConditionDescription([System.Runtime.CompilerServices.Nullable(1)] TriggerConditionDescription original)
		{
		}

		protected TriggerConditionDescription()
		{
		}
	}
}
