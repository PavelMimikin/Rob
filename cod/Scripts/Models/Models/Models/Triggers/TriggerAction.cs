using System;
using System.Runtime.CompilerServices;
using System.Text;

namespace Models.Models.Triggers
{
	[System.Runtime.CompilerServices.NullableContext(1)]
	[System.Runtime.CompilerServices.Nullable(0)]
	public abstract class TriggerAction : IEquatable<TriggerAction>
	{
		[System.Runtime.CompilerServices.NullableContext(0)]
		public class Sequence : TriggerAction, IEquatable<Sequence>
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

			public TriggerAction[] Actions { get; set; }

			public Sequence(TriggerAction[] Actions)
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
			public sealed override bool Equals(TriggerAction other)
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
			public void Deconstruct(out TriggerAction[] Actions)
			{
				Actions = null;
			}
		}

		[System.Runtime.CompilerServices.Nullable(0)]
		public class SetKinematicObjectsControllerChangeStateTimer : TriggerAction, IEquatable<SetKinematicObjectsControllerChangeStateTimer>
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

			public SetKinematicObjectsControllerChangeStateTimer(int KinematicObjectsControllerEntityId, int Timer, bool IgnoreCooldown)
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
			public sealed override bool Equals(TriggerAction other)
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
			public void Deconstruct(out int KinematicObjectsControllerEntityId, out int Timer, out bool IgnoreCooldown)
			{
				KinematicObjectsControllerEntityId = default(int);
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
		public static bool operator !=(TriggerAction left, TriggerAction right)
		{
			return false;
		}

		[System.Runtime.CompilerServices.NullableContext(2)]
		[CompilerGenerated]
		public static bool operator ==(TriggerAction left, TriggerAction right)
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
		public virtual bool Equals(TriggerAction other)
		{
			return false;
		}

		[CompilerGenerated]
		protected TriggerAction(TriggerAction original)
		{
		}

		protected TriggerAction()
		{
		}
	}
}
