namespace Game.Battle.NetStats.RateValue
{
	public interface IRateValue
	{
		long TotalCount { get; }

		float PeriodRate { get; }

		void Add(long count);
	}
}
