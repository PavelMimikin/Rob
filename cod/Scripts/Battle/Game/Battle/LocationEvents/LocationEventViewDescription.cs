using System;
using Core;
using Models.References;
using UnityEngine;
using UnityEngine.Localization;

namespace Game.Battle.LocationEvents
{
	[Serializable]
	public class LocationEventViewDescription
	{
		[field: SerializeField]
		public IdentifiedProperty<LocationEventDescription> Event { get; set; }

		[field: SerializeField]
		public LocalizedString PrepareDescription { get; set; }

		[field: SerializeField]
		public LocalizedString Description { get; set; }

		[field: SerializeField]
		public LocalizedString Title { get; set; }

		[field: SerializeField]
		public Sprite Icon { get; set; }

		[field: SerializeField]
		public Vector3 EntityMarkerPositionOffset { get; set; }
	}
}
