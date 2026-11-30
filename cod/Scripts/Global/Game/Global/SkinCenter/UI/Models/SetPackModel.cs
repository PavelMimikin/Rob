using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Framework.Core.Collections;
using Models.References.ShopPack;

namespace Game.Global.SkinCenter.UI.Models
{
	[IsReadOnly]
	public struct SetPackModel
	{
		public readonly long EndTs;

		public readonly ReadOnly.List<ShopPackDescription> Packs;

		public SetPackModel(long endTs, List<ShopPackDescription> packs)
		{
			EndTs = 0L;
			Packs = null;
		}
	}
}
