using System.Runtime.CompilerServices;
using Models.Data;
using Models.References.Buyer;

namespace Models.Models.Buyer
{
	public class BuyerModel
	{
		private readonly BuyerData _data;

		[CompilerGenerated]
		private readonly LocationBuyerDescription _003CDescription_003Ek__BackingField;

		public LocationBuyerDescription Description
		{
			[CompilerGenerated]
			get
			{
				return _003CDescription_003Ek__BackingField;
			}
		}

		public BuyerModel(BuyerData buyerData)
		{
		}
	}
}
