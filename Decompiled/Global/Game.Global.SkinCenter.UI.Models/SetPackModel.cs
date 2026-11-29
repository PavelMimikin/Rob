using System.Collections.Generic;
using Framework.Core.Collections;
using Models.References.ShopPack;

namespace Game.Global.SkinCenter.UI.Models;

public readonly struct SetPackModel(long endTs, List<ShopPackDescription> packs)
{
	public readonly long EndTs = 0L;

	public readonly ReadOnly.List<ShopPackDescription> Packs = null;
}
