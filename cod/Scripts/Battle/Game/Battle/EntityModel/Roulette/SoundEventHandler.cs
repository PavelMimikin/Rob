using System;
using AK.Wwise;
using Core;
using UnityEngine;

namespace Game.Battle.EntityModel.Roulette
{
	[Serializable]
	public class SoundEventHandler : EnumViewDescription
	{
		[field: SerializeField]
		public Event Event { get; private set; }
	}
}
