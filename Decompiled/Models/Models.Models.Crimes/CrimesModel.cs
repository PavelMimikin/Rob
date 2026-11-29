using Models.Data;
using Models.Models.CrimeCounter;

namespace Models.Models.Crimes;

public class CrimesModel
{
	private const int _counterMaxValue = int.MaxValue;

	public CrimeCounterModel KillsCount { get; }

	public CrimeCounterModel ExchangedCargoCount { get; }

	public CrimesModel(CrimesData data)
	{
	}

	public void Clear()
	{
	}
}
