using System;
using System.Runtime.CompilerServices;
using System.Text;
using Models.Models.TriggerContext;
using Models.Models.Triggers;
using References.Attributes;

namespace Models.References.Trigger;

[BinarySerializable]
public abstract record TriggerEventDescription
{
	public record KinematicObjectsControllerStateChanged(int KinematicObjectsControllerIndex) : TriggerEventDescription(null)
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
		public virtual bool Equals(KinematicObjectsControllerStateChanged? other)
		{
			return false;
		}

		[CompilerGenerated]
		protected KinematicObjectsControllerStateChanged(KinematicObjectsControllerStateChanged original)
			: base(null)
		{
		}

		[CompilerGenerated]
		public void Deconstruct(out int KinematicObjectsControllerIndex)
		{
			KinematicObjectsControllerIndex = default;
		}
	}

	public record KinematicObjectsControllerTouchedByWheel(int KinematicObjectsControllerIndex) : TriggerEventDescription(null)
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
		public virtual bool Equals(KinematicObjectsControllerTouchedByWheel? other)
		{
			return false;
		}

		[CompilerGenerated]
		protected KinematicObjectsControllerTouchedByWheel(KinematicObjectsControllerTouchedByWheel original)
			: base(null)
		{
		}

		[CompilerGenerated]
		public void Deconstruct(out int KinematicObjectsControllerIndex)
		{
			KinematicObjectsControllerIndex = default;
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

	public TriggerEvent Build(ITriggerContext context)
	{
		return null;
	}

	[CompilerGenerated]
	public override string ToString()
	{
		return null;
	}

	[CompilerGenerated]
	public virtual bool Equals(TriggerEventDescription? other)
	{
		return false;
	}
}
