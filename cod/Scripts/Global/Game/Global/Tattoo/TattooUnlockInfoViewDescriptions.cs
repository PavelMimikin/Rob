using Core;
using Models.References.Tattoo;
using UI;
using UnityEngine;

namespace Game.Global.Tattoo
{
	public class TattooUnlockInfoViewDescriptions : ViewDescriptions<TattooDescription, TattooUnlockInfoViewDescription>
	{
		[field: SerializeField]
		public Text CantApplyByYears { get; private set; }

		[field: SerializeField]
		public Text CantApplyByPrevious { get; private set; }
	}
}
