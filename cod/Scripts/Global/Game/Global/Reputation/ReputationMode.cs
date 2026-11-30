using System;
using System.Runtime.CompilerServices;
using System.Text;

namespace Game.Global.Reputation
{
	[System.Runtime.CompilerServices.NullableContext(1)]
	[System.Runtime.CompilerServices.Nullable(0)]
	public abstract class ReputationMode : IEquatable<ReputationMode>
	{
		[System.Runtime.CompilerServices.Nullable(0)]
		public class Main : ReputationMode, IEquatable<Main>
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

			public StepBlackScreenType StepBlackScreen { get; set; }

			public Main(StepBlackScreenType StepBlackScreen)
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
			public static bool operator !=(Main left, Main right)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public static bool operator ==(Main left, Main right)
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
			public sealed override bool Equals(ReputationMode other)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public virtual bool Equals(Main other)
			{
				return false;
			}

			[CompilerGenerated]
			protected Main(Main original)
				: base(null)
			{
			}

			[CompilerGenerated]
			public void Deconstruct(out StepBlackScreenType StepBlackScreen)
			{
				StepBlackScreen = default(StepBlackScreenType);
			}
		}

		[System.Runtime.CompilerServices.Nullable(0)]
		public class Close : ReputationMode, IEquatable<Close>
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

			public StepBlackScreenType StepBlackScreen { get; set; }

			public Close(StepBlackScreenType StepBlackScreen)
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
			public static bool operator !=(Close left, Close right)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public static bool operator ==(Close left, Close right)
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
			public sealed override bool Equals(ReputationMode other)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public virtual bool Equals(Close other)
			{
				return false;
			}

			[CompilerGenerated]
			protected Close(Close original)
				: base(null)
			{
			}

			[CompilerGenerated]
			public void Deconstruct(out StepBlackScreenType StepBlackScreen)
			{
				StepBlackScreen = default(StepBlackScreenType);
			}
		}

		[System.Runtime.CompilerServices.NullableContext(0)]
		public enum StepBlackScreenType
		{
			None = 0,
			StartBlackScreen = 1,
			PlayingBlackScreen = 2,
			EndBlackScreen = 3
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
		public static bool operator !=(ReputationMode left, ReputationMode right)
		{
			return false;
		}

		[System.Runtime.CompilerServices.NullableContext(2)]
		[CompilerGenerated]
		public static bool operator ==(ReputationMode left, ReputationMode right)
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
		public virtual bool Equals(ReputationMode other)
		{
			return false;
		}

		[CompilerGenerated]
		protected ReputationMode(ReputationMode original)
		{
		}

		protected ReputationMode()
		{
		}
	}
}
