using Core;
using Models.References.Tattoo;
using UI;
using UnityEngine;

namespace Game.Global.Prison
{
	public class TattooViewDescriptions : ViewDescriptions<TattooDescription, TattooViewDescription>
	{
		[field: SerializeField]
		public Text<int>.ReadOnly AvailableNextReward { get; private set; }

		[field: SerializeField]
		public Text<int>.ReadOnly DisableNextReward { get; private set; }
	}
}
