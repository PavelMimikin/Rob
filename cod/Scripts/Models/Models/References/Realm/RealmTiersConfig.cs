using System;
using System.Runtime.CompilerServices;
using References.Attributes;

namespace Models.References.Realm
{
	[BinarySerializable]
	public class RealmTiersConfig
	{
		[CompilerGenerated]
		private readonly Func<TierDescription> _003CTier1Func_003Ek__BackingField;

		[CompilerGenerated]
		private readonly Func<TierDescription> _003CTier2Func_003Ek__BackingField;

		[CompilerGenerated]
		private readonly Func<TierDescription> _003CTier3Func_003Ek__BackingField;

		public Func<TierDescription> Tier1Func
		{
			[CompilerGenerated]
			get
			{
				return _003CTier1Func_003Ek__BackingField;
			}
		}

		public TierDescription Tier1
		{
			get
			{
				return null;
			}
		}

		public Func<TierDescription> Tier2Func
		{
			[CompilerGenerated]
			get
			{
				return _003CTier2Func_003Ek__BackingField;
			}
		}

		public TierDescription Tier2
		{
			get
			{
				return null;
			}
		}

		public Func<TierDescription> Tier3Func
		{
			[CompilerGenerated]
			get
			{
				return _003CTier3Func_003Ek__BackingField;
			}
		}

		public TierDescription Tier3
		{
			get
			{
				return null;
			}
		}

		public RealmTiersConfig(Func<TierDescription> tier1Func, Func<TierDescription> tier2Func, Func<TierDescription> tier3Func)
		{
		}
	}
}
