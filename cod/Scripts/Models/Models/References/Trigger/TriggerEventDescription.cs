using System;
using System.Runtime.CompilerServices;
using System.Text;
using Models.Models.TriggerContext;
using Models.Models.Triggers;
using References.Attributes;

namespace Models.References.Trigger
{
	[System.Runtime.CompilerServices.NullableContext(1)]
	[System.Runtime.CompilerServices.Nullable(0)]
	[BinarySerializable]
	public abstract class TriggerEventDescription : IEquatable<TriggerEventDescription>
	{
		[System.Runtime.CompilerServices.Nullable(0)]
		public class KinematicObjectsControllerStateChanged : TriggerEventDescription, IEquatable<KinematicObjectsControllerStateChanged>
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

			public KinematicObjectsControllerStateChanged(int KinematicObjectsControllerIndex)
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
			public sealed override bool Equals(TriggerEventDescription other)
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
			public void Deconstruct(out int KinematicObjectsControllerIndex)
			{
				KinematicObjectsControllerIndex = default(int);
			}
		}

		[System.Runtime.CompilerServices.Nullable(0)]
		public class KinematicObjectsControllerTouchedByWheel : TriggerEventDescription, IEquatable<KinematicObjectsControllerTouchedByWheel>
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

			public KinematicObjectsControllerTouchedByWheel(int KinematicObjectsControllerIndex)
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
			public sealed override bool Equals(TriggerEventDescription other)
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
			public void Deconstruct(out int KinematicObjectsControllerIndex)
			{
				KinematicObjectsControllerIndex = default(int);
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

		[System.Runtime.CompilerServices.NullableContext(0)]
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
		protected virtual bool PrintMembers(StringBuilder builder)
		{
			return false;
		}

		[System.Runtime.CompilerServices.NullableContext(2)]
		[CompilerGenerated]
		public static bool operator !=(TriggerEventDescription left, TriggerEventDescription right)
		{
			return false;
		}

		[System.Runtime.CompilerServices.NullableContext(2)]
		[CompilerGenerated]
		public static bool operator ==(TriggerEventDescription left, TriggerEventDescription right)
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
		public virtual bool Equals(TriggerEventDescription other)
		{
			return false;
		}

		[CompilerGenerated]
		protected TriggerEventDescription(TriggerEventDescription original)
		{
		}

		protected TriggerEventDescription()
		{
		}
	}
}
