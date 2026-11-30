using System.Runtime.CompilerServices;
using References.Attributes;

namespace Models.References.Cargo
{
	[BinarySerializable]
	public class CargoExchangerConfig
	{
		[CompilerGenerated]
		private readonly int _003CMaxCashAmount_003Ek__BackingField;

		[CompilerGenerated]
		private readonly int _003CMaxCargoAmount_003Ek__BackingField;

		[CompilerGenerated]
		private readonly int _003CMaxPutCargoQueueLength_003Ek__BackingField;

		public int MaxCashAmount
		{
			[CompilerGenerated]
			get
			{
				return _003CMaxCashAmount_003Ek__BackingField;
			}
		}

		public int MaxCargoAmount
		{
			[CompilerGenerated]
			get
			{
				return _003CMaxCargoAmount_003Ek__BackingField;
			}
		}

		public int MaxPutCargoQueueLength
		{
			[CompilerGenerated]
			get
			{
				return _003CMaxPutCargoQueueLength_003Ek__BackingField;
			}
		}

		public CargoExchangerConfig(int maxCashAmount, int maxCargoAmount, int maxPutCargoQueueLength)
		{
		}
	}
}
