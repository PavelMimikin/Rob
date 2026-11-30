using System.Runtime.CompilerServices;
using Framework.Replication.Data;
using Framework.Replication.Data.Dictionary;
using Framework.Replication.Data.Primitive;
using Models.References.Roulette;

namespace Models.Data
{
	public class RouletteData : CompositeData
	{
		[CompilerGenerated]
		private readonly LocationRouletteDescription _003CDescription_003Ek__BackingField;

		[CompilerGenerated]
		private readonly DictionaryData<RouletteBetDescription, RouletteBetData> _003CBetsData_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IntData _003CWinningNumber_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<RoulettePhaseDescription> _003CPhase_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<long> _003CPhaseEndTs_003Ek__BackingField;

		public LocationRouletteDescription Description
		{
			[CompilerGenerated]
			get
			{
				return _003CDescription_003Ek__BackingField;
			}
		}

		public DictionaryData<RouletteBetDescription, RouletteBetData> BetsData
		{
			[CompilerGenerated]
			get
			{
				return _003CBetsData_003Ek__BackingField;
			}
		}

		public IntData WinningNumber
		{
			[CompilerGenerated]
			get
			{
				return _003CWinningNumber_003Ek__BackingField;
			}
		}

		public IPrimitiveData<RoulettePhaseDescription> Phase
		{
			[CompilerGenerated]
			get
			{
				return _003CPhase_003Ek__BackingField;
			}
		}

		public IPrimitiveData<long> PhaseEndTs
		{
			[CompilerGenerated]
			get
			{
				return _003CPhaseEndTs_003Ek__BackingField;
			}
		}

		public RouletteData(LocationRouletteDescription description)
		{
		}
	}
}
