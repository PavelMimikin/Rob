using Models.Data;
using Models.References.Buyer;

namespace Models.Models.Buyer;

public class BuyerModel
{
	private readonly BuyerData _data;

	public LocationBuyerDescription Description { get; }

	public BuyerModel(BuyerData buyerData)
	{
	}
}
