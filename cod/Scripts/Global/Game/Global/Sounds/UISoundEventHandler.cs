using System;
using AK.Wwise;
using Core;
using UnityEngine;

namespace Game.Global.Sounds
{
	[Serializable]
	public class UISoundEventHandler : EnumViewDescription
	{
		[field: SerializeField]
		public Event Event { get; private set; }
	}
}
