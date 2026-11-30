using System;
using UnityEngine;

namespace Game.Global.UI.Carousel
{
	[Serializable]
	public class CarouselDurations
	{
		[field: SerializeField]
		public float ShowDuration { get; private set; }

		[field: SerializeField]
		public float SwitchDuration { get; private set; }
	}
}
