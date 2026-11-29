using System;
using System.Runtime.CompilerServices;
using System.Text;

namespace Game.Global.Reputation;

public abstract record ReputationMode
{
	public record Main(StepBlackScreenType StepBlackScreen) : ReputationMode(null)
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
		public virtual bool Equals(Main? other)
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
			StepBlackScreen = default;
		}
	}

	public record Close(StepBlackScreenType StepBlackScreen) : ReputationMode(null)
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
		public virtual bool Equals(Close? other)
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
			StepBlackScreen = default;
		}
	}

	public enum StepBlackScreenType
	{
		None,
		StartBlackScreen,
		PlayingBlackScreen,
		EndBlackScreen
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
	public virtual bool Equals(ReputationMode? other)
	{
		return false;
	}
}
