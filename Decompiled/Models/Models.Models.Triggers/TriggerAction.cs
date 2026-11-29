using System;
using System.Runtime.CompilerServices;
using System.Text;

namespace Models.Models.Triggers;

public abstract record TriggerAction
{
	public record Sequence(TriggerAction[] Actions) : TriggerAction(null)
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

		public TriggerAction[] Actions { get; set; }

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
		public virtual bool Equals(Sequence? other)
		{
			return false;
		}

		[CompilerGenerated]
		protected Sequence(Sequence original)
			: base(null)
		{
		}

		[CompilerGenerated]
		public void Deconstruct(out TriggerAction[] Actions)
		{
			Actions = null;
		}
	}

	public record SetKinematicObjectsControllerChangeStateTimer(int KinematicObjectsControllerEntityId, int Timer, bool IgnoreCooldown) : TriggerAction(null)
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

		public int Timer { get; set; }

		public bool IgnoreCooldown { get; set; }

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
		public virtual bool Equals(SetKinematicObjectsControllerChangeStateTimer? other)
		{
			return false;
		}

		[CompilerGenerated]
		protected SetKinematicObjectsControllerChangeStateTimer(SetKinematicObjectsControllerChangeStateTimer original)
			: base(null)
		{
		}

		[CompilerGenerated]
		public void Deconstruct(out int KinematicObjectsControllerEntityId, out int Timer, out bool IgnoreCooldown)
		{
			KinematicObjectsControllerEntityId = default;
			Timer = default;
			IgnoreCooldown = default;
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
	public virtual bool Equals(TriggerAction? other)
	{
		return false;
	}
}
