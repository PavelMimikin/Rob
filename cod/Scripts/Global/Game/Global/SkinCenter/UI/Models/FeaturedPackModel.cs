using Models.References.ShopPack;

namespace Game.Global.SkinCenter.UI.Models
{
	public class FeaturedPackModel
	{
		public readonly ShopPackDescription Pack;

		public readonly long EndTs;

		public readonly int CryptoCoinsPrice;

		public FeaturedPackModel(ShopPackDescription pack, long endTs, int cryptoCoinsPrice)
		{
		}
	}
}
