using System.Runtime.CompilerServices;
using Framework.Replication.Data;
using Framework.Replication.Data.Primitive;
using Models.References.Buyer;

namespace Models.Data
{
	public class BuyerData : CompositeData
	{
		[CompilerGenerated]
		private readonly LocationBuyerDescription _003CDescription_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<int> _003CCashAmount_003Ek__BackingField;

		public LocationBuyerDescription Description
		{
			[CompilerGenerated]
			get
			{
				return _003CDescription_003Ek__BackingField;
			}
		}

		public IPrimitiveData<int> CashAmount
		{
			[CompilerGenerated]
			get
			{
				return _003CCashAmount_003Ek__BackingField;
			}
		}

		public BuyerData(LocationBuyerDescription locationBuyerDescription)
		{
		}
	}
}
