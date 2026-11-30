using System.Runtime.CompilerServices;
using References.Attributes;

namespace Models.References.Prison
{
	[BinarySerializable]
	public class ImprisonmentYearsConfig
	{
		[CompilerGenerated]
		private readonly int _003CStartValue_003Ek__BackingField;

		[CompilerGenerated]
		private readonly int _003CMaxValue_003Ek__BackingField;

		[CompilerGenerated]
		private readonly int _003CPrisonEscapeYears_003Ek__BackingField;

		[CompilerGenerated]
		private readonly int _003CDocumentForgeryYears_003Ek__BackingField;

		[CompilerGenerated]
		private readonly int _003CRealmAssetsBaseYears_003Ek__BackingField;

		[CompilerGenerated]
		private readonly int _003CRealmAssetsValueForYear_003Ek__BackingField;

		[CompilerGenerated]
		private readonly int _003CMaxRealmAssetsYears_003Ek__BackingField;

		[CompilerGenerated]
		private readonly int _003CMaxTotalYearsPerRealm_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ExpiringResourceDescription _003CDailyLimit_003Ek__BackingField;

		[CompilerGenerated]
		private readonly int _003CTotalLimit_003Ek__BackingField;

		public int StartValue
		{
			[CompilerGenerated]
			get
			{
				return _003CStartValue_003Ek__BackingField;
			}
		}

		public int MaxValue
		{
			[CompilerGenerated]
			get
			{
				return _003CMaxValue_003Ek__BackingField;
			}
		}

		public int PrisonEscapeYears
		{
			[CompilerGenerated]
			get
			{
				return _003CPrisonEscapeYears_003Ek__BackingField;
			}
		}

		public int DocumentForgeryYears
		{
			[CompilerGenerated]
			get
			{
				return _003CDocumentForgeryYears_003Ek__BackingField;
			}
		}

		public int RealmAssetsBaseYears
		{
			[CompilerGenerated]
			get
			{
				return _003CRealmAssetsBaseYears_003Ek__BackingField;
			}
		}

		public int RealmAssetsValueForYear
		{
			[CompilerGenerated]
			get
			{
				return _003CRealmAssetsValueForYear_003Ek__BackingField;
			}
		}

		public int MaxRealmAssetsYears
		{
			[CompilerGenerated]
			get
			{
				return _003CMaxRealmAssetsYears_003Ek__BackingField;
			}
		}

		public int MaxTotalYearsPerRealm
		{
			[CompilerGenerated]
			get
			{
				return _003CMaxTotalYearsPerRealm_003Ek__BackingField;
			}
		}

		public ExpiringResourceDescription DailyLimit
		{
			[CompilerGenerated]
			get
			{
				return _003CDailyLimit_003Ek__BackingField;
			}
		}

		public int TotalLimit
		{
			[CompilerGenerated]
			get
			{
				return _003CTotalLimit_003Ek__BackingField;
			}
		}

		public ImprisonmentYearsConfig(int startValue, int maxValue, int prisonEscapeYears, int documentForgeryYears, int realmAssetsBaseYears, int realmAssetsValueForYear, int maxRealmAssetsYears, int maxTotalYearsPerRealm, ExpiringResourceDescription dailyLimit, int totalLimit)
		{
		}
	}
}
