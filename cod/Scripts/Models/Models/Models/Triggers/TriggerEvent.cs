using System;
using System.Runtime.CompilerServices;
using System.Text;

namespace Models.Models.Triggers
{
	[System.Runtime.CompilerServices.NullableContext(1)]
	[System.Runtime.CompilerServices.Nullable(0)]
	public abstract class TriggerEvent : IEquatable<TriggerEvent>
	{
		[System.Runtime.CompilerServices.Nullable(0)]
		public class KinematicObjectsControllerStateChanged : TriggerEvent, IEquatable<KinematicObjectsControllerStateChanged>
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

			public KinematicObjectsControllerStateChanged(int KinematicObjectsControllerEntityId)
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
			public static bool operator !=(KinematicObjectsControllerStateChanged left, KinematicObjectsControllerStateChanged right)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public static bool operator ==(KinematicObjectsControllerStateChanged left, KinematicObjectsControllerStateChanged right)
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
			public sealed override bool Equals(TriggerEvent other)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public virtual bool Equals(KinematicObjectsControllerStateChanged other)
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
				KinematicObjectsControllerEntityId = default(int);
			}
		}

		[System.Runtime.CompilerServices.Nullable(0)]
		public class KinematicObjectsControllerTouchedByWheel : TriggerEvent, IEquatable<KinematicObjectsControllerTouchedByWheel>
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

			public KinematicObjectsControllerTouchedByWheel(int KinematicObjectsControllerEntityId)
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
			public static bool operator !=(KinematicObjectsControllerTouchedByWheel left, KinematicObjectsControllerTouchedByWheel right)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public static bool operator ==(KinematicObjectsControllerTouchedByWheel left, KinematicObjectsControllerTouchedByWheel right)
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
			public sealed override bool Equals(TriggerEvent other)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public virtual bool Equals(KinematicObjectsControllerTouchedByWheel other)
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
				KinematicObjectsControllerEntityId = default(int);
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
		public static bool operator !=(TriggerEvent left, TriggerEvent right)
		{
			return false;
		}

		[System.Runtime.CompilerServices.NullableContext(2)]
		[CompilerGenerated]
		public static bool operator ==(TriggerEvent left, TriggerEvent right)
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
		public virtual bool Equals(TriggerEvent other)
		{
			return false;
		}

		[CompilerGenerated]
		protected TriggerEvent(TriggerEvent original)
		{
		}

		protected TriggerEvent()
		{
		}
	}
}
