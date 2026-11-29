using System;
using System.Runtime.CompilerServices;
using System.Text;
using Models.References.KinematicObject;
using Models.References.Vehicle;

namespace Models.Models.Triggers;

public abstract record TriggerCondition
{
	public record NoCondition() : TriggerCondition(null)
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

	public record AndCondition(TriggerCondition[] Conditions) : TriggerCondition(null)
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

		public TriggerCondition[] Conditions { get; set; }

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
		public void Deconstruct(out TriggerCondition[] Conditions)
		{
			Conditions = null;
		}
	}

	public record KinematicObjectsControllerState(int KinematicObjectsControllerEntityId, KinematicObjectMovementStateDescription State) : TriggerCondition(null)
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

		public KinematicObjectMovementStateDescription State { get; set; }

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

		[CompilerGenerated]
		public void Deconstruct(out int KinematicObjectsControllerEntityId, out KinematicObjectMovementStateDescription State)
		{
			KinematicObjectsControllerEntityId = default;
			State = null;
		}
	}

	public record KinematicObjectsControllerTransitionState(int KinematicObjectsControllerEntityId, bool InTransition) : TriggerCondition(null)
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
		public void Deconstruct(out int KinematicObjectsControllerEntityId, out bool InTransition)
		{
			KinematicObjectsControllerEntityId = default;
			InTransition = default;
		}
	}

	public record KinematicObjectsControllerInTransitionToState(int KinematicObjectsControllerEntityId, KinematicObjectMovementStateDescription State) : TriggerCondition(null)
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

		public KinematicObjectMovementStateDescription State { get; set; }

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

		[CompilerGenerated]
		public void Deconstruct(out int KinematicObjectsControllerEntityId, out KinematicObjectMovementStateDescription State)
		{
			KinematicObjectsControllerEntityId = default;
			State = null;
		}
	}

	public record EventSourceEntityIsVehicleWithType(VehicleTypeDescription Type) : TriggerCondition(null)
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

		public VehicleTypeDescription Type { get; set; }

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
	public virtual bool Equals(TriggerCondition? other)
	{
		return false;
	}
}
