using System;
using System.Runtime.CompilerServices;
using System.Text;

namespace Models.Models.Triggers;

public abstract record TriggerEvent
{
	public record KinematicObjectsControllerStateChanged(int KinematicObjectsControllerEntityId) : TriggerEvent(null)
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
		public void Deconstruct(out int KinematicObjectsControllerEntityId)
		{
			KinematicObjectsControllerEntityId = default;
		}
	}

	public record KinematicObjectsControllerTouchedByWheel(int KinematicObjectsControllerEntityId) : TriggerEvent(null)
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
		public void Deconstruct(out int KinematicObjectsControllerEntityId)
		{
			KinematicObjectsControllerEntityId = default;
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
	public virtual bool Equals(TriggerEvent? other)
	{
		return false;
	}
}
