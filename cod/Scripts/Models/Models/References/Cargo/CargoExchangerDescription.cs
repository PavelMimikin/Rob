using System.Runtime.CompilerServices;
using Models.Utils.EnumItem;
using References.Attributes;

namespace Models.References.Cargo
{
	[BinarySerializable]
	public class CargoExchangerDescription : MyEnumItem
	{
		[CompilerGenerated]
		private readonly bool _003CIsSettlementLocked_003Ek__BackingField;

		public bool IsSettlementLocked
		{
			[CompilerGenerated]
			get
			{
				return _003CIsSettlementLocked_003Ek__BackingField;
			}
		}

		public CargoExchangerDescription(string id, int index, bool isSettlementLocked)
			: base(null, 0)
		{
		}
	}
}
