using References.Attributes;

namespace Models.References.Prison;

[BinarySerializable]
public class ImprisonmentYearsConfig
{
	public int StartValue { get; }

	public int MaxValue { get; }

	public int PrisonEscapeYears { get; }

	public int DocumentForgeryYears { get; }

	public int RealmAssetsBaseYears { get; }

	public int RealmAssetsValueForYear { get; }

	public int MaxRealmAssetsYears { get; }

	public int MaxTotalYearsPerRealm { get; }

	public ExpiringResourceDescription DailyLimit { get; }

	public int TotalLimit { get; }

	public ImprisonmentYearsConfig(int startValue, int maxValue, int prisonEscapeYears, int documentForgeryYears, int realmAssetsBaseYears, int realmAssetsValueForYear, int maxRealmAssetsYears, int maxTotalYearsPerRealm, ExpiringResourceDescription dailyLimit, int totalLimit)
	{
	}
}
