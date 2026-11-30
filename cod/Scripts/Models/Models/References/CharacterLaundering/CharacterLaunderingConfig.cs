using System.Runtime.CompilerServices;
using References.Attributes;

namespace Models.References.CharacterLaundering
{
	[BinarySerializable]
	public class CharacterLaunderingConfig
	{
		[CompilerGenerated]
		private readonly long _003CPeriod_003Ek__BackingField;

		[CompilerGenerated]
		private readonly int _003CDirtyCashPerPeriod_003Ek__BackingField;

		[CompilerGenerated]
		private readonly float _003CDirtyToCleanCashModifier_003Ek__BackingField;

		[CompilerGenerated]
		private readonly int _003CMaxDirtyCashAmount_003Ek__BackingField;

		public long Period
		{
			[CompilerGenerated]
			get
			{
				return _003CPeriod_003Ek__BackingField;
			}
		}

		public int DirtyCashPerPeriod
		{
			[CompilerGenerated]
			get
			{
				return _003CDirtyCashPerPeriod_003Ek__BackingField;
			}
		}

		public float DirtyToCleanCashModifier
		{
			[CompilerGenerated]
			get
			{
				return _003CDirtyToCleanCashModifier_003Ek__BackingField;
			}
		}

		public int MaxDirtyCashAmount
		{
			[CompilerGenerated]
			get
			{
				return _003CMaxDirtyCashAmount_003Ek__BackingField;
			}
		}

		public CharacterLaunderingConfig(long period, int dirtyCashPerPeriod, float dirtyToCleanCashModifier, int maxDirtyCashAmount)
		{
		}
	}
}
