using System.Runtime.CompilerServices;
using Models.Data;
using Models.Models.CrimeCounter;

namespace Models.Models.Crimes
{
	public class CrimesModel
	{
		private const int _counterMaxValue = int.MaxValue;

		[CompilerGenerated]
		private readonly CrimeCounterModel _003CKillsCount_003Ek__BackingField;

		[CompilerGenerated]
		private readonly CrimeCounterModel _003CExchangedCargoCount_003Ek__BackingField;

		public CrimeCounterModel KillsCount
		{
			[CompilerGenerated]
			get
			{
				return _003CKillsCount_003Ek__BackingField;
			}
		}

		public CrimeCounterModel ExchangedCargoCount
		{
			[CompilerGenerated]
			get
			{
				return _003CExchangedCargoCount_003Ek__BackingField;
			}
		}

		public CrimesModel(CrimesData data)
		{
		}

		public void Clear()
		{
		}
	}
}
