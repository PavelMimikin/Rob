using System;
using System.Runtime.CompilerServices;
using System.Text;
using Models.Models.TriggerContext;
using Models.Models.Triggers;
using Models.References.KinematicObject;
using Models.References.Vehicle;
using References.Attributes;

namespace Models.References.Trigger;

[BinarySerializable]
public abstract record TriggerConditionDescription
{
	public record NoCondition() : TriggerConditionDescription(null)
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

		[CompilerGenerated]
		public virtual bool Equals(NoCondition? other)
		{
			return false;
		}

		[CompilerGenerated]
		protected NoCondition(NoCondition original)
			: base(null)
		{
		}
	}

	public record AndCondition(TriggerConditionDescription[] Conditions) : TriggerConditionDescription(null)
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

		public TriggerConditionDescription[] Conditions { get; set; }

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

		[CompilerGenerated]
		public virtual bool Equals(AndCondition? other)
		{
			return false;
		}

		[CompilerGenerated]
		protected AndCondition(AndCondition original)
			: base(null)
		{
		}

		[CompilerGenerated]
		public void Deconstruct(out TriggerConditionDescription[] Conditions)
		{
			Conditions = null;
		}
	}

	public record KinematicObjectsControllerState : TriggerConditionDescription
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

		public int KinematicObjectsControllerIndex { get; }

		public Func<KinematicObjectMovementStateDescription> StateFunc { get; }

		public KinematicObjectMovementStateDescription State => null;

		public KinematicObjectsControllerState(int kinematicObjectsControllerIndex, Func<KinematicObjectMovementStateDescription> stateFunc)
			: base(null)
		{
		}

		public static KinematicObjectsControllerState New(int kinematicObjectsControllerIndex, KinematicObjectMovementStateDescription state)
		{
			return null;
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

		[CompilerGenerated]
		public virtual bool Equals(KinematicObjectsControllerState? other)
		{
			return false;
		}

		[CompilerGenerated]
		protected KinematicObjectsControllerState(KinematicObjectsControllerState original)
			: base(null)
		{
		}
	}

	public record KinematicObjectsControllerTransitionState(int KinematicObjectsControllerIndex, bool InTransition) : TriggerConditionDescription(null)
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

		[CompilerGenerated]
		public virtual bool Equals(KinematicObjectsControllerTransitionState? other)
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
			KinematicObjectsControllerIndex = default;
			InTransition = default;
		}
	}

	public record KinematicObjectsControllerInTransitionToState : TriggerConditionDescription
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

		public int KinematicObjectsControllerIndex { get; }

		public Func<KinematicObjectMovementStateDescription> StateFunc { get; }

		public KinematicObjectMovementStateDescription State => null;

		public KinematicObjectsControllerInTransitionToState(int kinematicObjectsControllerIndex, Func<KinematicObjectMovementStateDescription> stateFunc)
			: base(null)
		{
		}

		public static KinematicObjectsControllerInTransitionToState New(int kinematicObjectsControllerIndex, KinematicObjectMovementStateDescription state)
		{
			return null;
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

		[CompilerGenerated]
		public virtual bool Equals(KinematicObjectsControllerInTransitionToState? other)
		{
			return false;
		}

		[CompilerGenerated]
		protected KinematicObjectsControllerInTransitionToState(KinematicObjectsControllerInTransitionToState original)
			: base(null)
		{
		}
	}

	public record EventSourceEntityIsVehicleWithType : TriggerConditionDescription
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

		public Func<VehicleTypeDescription> TypeFunc { get; }

		public VehicleTypeDescription Type => null;

		public EventSourceEntityIsVehicleWithType(Func<VehicleTypeDescription> typeFunc)
			: base(null)
		{
		}

		public static EventSourceEntityIsVehicleWithType New(VehicleTypeDescription type)
		{
			return null;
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

		[CompilerGenerated]
		public virtual bool Equals(EventSourceEntityIsVehicleWithType? other)
		{
			return false;
		}

		[CompilerGenerated]
		protected EventSourceEntityIsVehicleWithType(EventSourceEntityIsVehicleWithType original)
			: base(null)
		{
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

	public TriggerCondition Build(ITriggerContext context)
	{
		return null;
	}

	[CompilerGenerated]
	public override string ToString()
	{
		return null;
	}

	[CompilerGenerated]
	public virtual bool Equals(TriggerConditionDescription? other)
	{
		return false;
	}
}
