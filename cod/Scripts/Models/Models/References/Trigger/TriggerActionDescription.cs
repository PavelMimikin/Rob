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
	public abstract class TriggerActionDescription : IEquatable<TriggerActionDescription>
	{
		[System.Runtime.CompilerServices.NullableContext(0)]
		public class Sequence : TriggerActionDescription, IEquatable<Sequence>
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

			public TriggerActionDescription[] Actions { get; set; }

			public Sequence(TriggerActionDescription[] Actions)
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
			public static bool operator !=(Sequence left, Sequence right)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public static bool operator ==(Sequence left, Sequence right)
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
			public sealed override bool Equals(TriggerActionDescription other)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public virtual bool Equals(Sequence other)
			{
				return false;
			}

			[CompilerGenerated]
			protected Sequence([System.Runtime.CompilerServices.Nullable(1)] Sequence original)
				: base(null)
			{
			}

			[CompilerGenerated]
			public void Deconstruct(out TriggerActionDescription[] Actions)
			{
				Actions = null;
			}
		}

		[System.Runtime.CompilerServices.Nullable(0)]
		public class SetKinematicObjectsControllerChangeStateTimer : TriggerActionDescription, IEquatable<SetKinematicObjectsControllerChangeStateTimer>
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

			public SetKinematicObjectsControllerChangeStateTimer(int KinematicObjectsControllerIndex, int Timer, bool IgnoreCooldown)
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
			public static bool operator !=(SetKinematicObjectsControllerChangeStateTimer left, SetKinematicObjectsControllerChangeStateTimer right)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public static bool operator ==(SetKinematicObjectsControllerChangeStateTimer left, SetKinematicObjectsControllerChangeStateTimer right)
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
			public sealed override bool Equals(TriggerActionDescription other)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public virtual bool Equals(SetKinematicObjectsControllerChangeStateTimer other)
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
				KinematicObjectsControllerIndex = default(int);
				Timer = default(int);
				IgnoreCooldown = default(bool);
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
		protected virtual bool PrintMembers(StringBuilder builder)
		{
			return false;
		}

		[System.Runtime.CompilerServices.NullableContext(2)]
		[CompilerGenerated]
		public static bool operator !=(TriggerActionDescription left, TriggerActionDescription right)
		{
			return false;
		}

		[System.Runtime.CompilerServices.NullableContext(2)]
		[CompilerGenerated]
		public static bool operator ==(TriggerActionDescription left, TriggerActionDescription right)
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
		public virtual bool Equals(TriggerActionDescription other)
		{
			return false;
		}

		[CompilerGenerated]
		protected TriggerActionDescription(TriggerActionDescription original)
		{
		}

		protected TriggerActionDescription()
		{
		}
	}
}
