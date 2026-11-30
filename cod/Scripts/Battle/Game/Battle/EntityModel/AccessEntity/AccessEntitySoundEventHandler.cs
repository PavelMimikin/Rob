using System;
using AK.Wwise;
using Core;
using UnityEngine;

namespace Game.Battle.EntityModel.AccessEntity
{
	[Serializable]
	public class AccessEntitySoundEventHandler : EnumViewDescription
	{
		[field: SerializeField]
		public bool IsLoop { get; private set; }

		[field: SerializeField]
		public Event Event { get; private set; }
	}
}
