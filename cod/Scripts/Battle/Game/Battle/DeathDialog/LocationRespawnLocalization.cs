using System;
using Core;
using Models.References.Location;
using UnityEngine;
using UnityEngine.Localization;

namespace Game.Battle.DeathDialog
{
	[Serializable]
	public class LocationRespawnLocalization
	{
		[field: SerializeField]
		public IdentifiedProperty<LocationDescription> Location { get; private set; }

		[field: SerializeField]
		public LocalizedString Title { get; private set; }
	}
}
