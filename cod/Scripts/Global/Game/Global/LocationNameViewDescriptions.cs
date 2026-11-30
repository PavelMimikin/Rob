using Core;
using Models.References.Location;
using UI;
using UnityEngine;

namespace Game.Global
{
	public class LocationNameViewDescriptions : ViewDescriptions<LocationDescription, LocationNameViewDescription>
	{
		[field: SerializeField]
		public Text RealmName { get; private set; }

		[field: SerializeField]
		public Text ClanBattleName { get; private set; }
	}
}
