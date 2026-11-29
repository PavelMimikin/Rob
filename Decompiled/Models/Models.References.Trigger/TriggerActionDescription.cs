using System;
using System.Runtime.CompilerServices;
using System.Text;
using Models.Models.TriggerContext;
using Models.Models.Triggers;
using References.Attributes;

namespace Models.References.Trigger;

[BinarySerializable]
public abstract record TriggerActionDescription
{
	public record Sequence(TriggerActionDescription[] Actions) : TriggerActionDescription(null)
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

		public TriggerActionDescription[] Actions { get; set; }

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
		public void Deconstruct(out TriggerActionDescription[] Actions)
		{
			Actions = null;
		}
	}

	public record SetKinematicObjectsControllerChangeStateTimer(int KinematicObjectsControllerIndex, int Timer, bool IgnoreCooldown) : TriggerActionDescription(null)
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
		public void Deconstruct(out int KinematicObjectsControllerIndex, out int Timer, out bool IgnoreCooldown)
		{
			KinematicObjectsControllerIndex = default;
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

	public TriggerAction Build(ITriggerContext context)
	{
		return null;
	}

	[CompilerGenerated]
	public override string ToString()
	{
		return null;
	}

	[CompilerGenerated]
	public virtual bool Equals(TriggerActionDescription? other)
	{
		return false;
	}
}
