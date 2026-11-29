using Framework.Core.Identified;

namespace Game.Global.SkinCenter.ViewDescriptions;

public class SkinCenterCryptoCoinsTierDescription : Identified
{
	public static SkinCenterCryptoCoinsTierDescription Coins_0 { get; }

	public static SkinCenterCryptoCoinsTierDescription Coins_100 { get; }

	public static SkinCenterCryptoCoinsTierDescription Coins_1_000 { get; }

	private SkinCenterCryptoCoinsTierDescription(string id)
		: base(null)
	{
	}
}
