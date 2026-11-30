using System.Collections.Generic;
using Game.Global.SkinCenter.ViewDescriptions.Base;

namespace Game.Global.SkinCenter.ViewDescriptions
{
	public class SkinCenterCryptoCoinsViewDescriptions : SkinCenterCellViewDescriptions<SkinCenterCryptoCoinsTierDescription, SkinCenterCryptoCoinsViewDescription>
	{
		private readonly List<SkinCenterCryptoCoinsViewDescription> _byCryptoCoinsDesc;

		public SkinCenterCryptoCoinsViewDescription GetByCryptoCoins(int cryptoCoins)
		{
			return null;
		}

		protected override void AfterDeserialize()
		{
		}
	}
}
