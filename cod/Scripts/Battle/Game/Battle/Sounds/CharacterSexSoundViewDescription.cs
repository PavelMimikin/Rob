using System;
using AK.Wwise;
using Core;
using Models.References.Character.Customizer;
using UnityEngine;

namespace Game.Battle.Sounds
{
	[Serializable]
	public class CharacterSexSoundViewDescription : EnumViewDescription
	{
		[field: SerializeField]
		public Event Male { get; private set; }

		[field: SerializeField]
		public Event Female { get; private set; }

		public Event Get(CharacterSexDescription sex)
		{
			return null;
		}
	}
}
