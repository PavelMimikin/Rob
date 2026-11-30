using System;
using Core;
using Framework.Core.Identified;
using Models.References.Location;
using UnityEngine;

namespace Game.Battle.ContactType
{
	[Serializable]
	public class LocationSurfaceTypeDescription : IIdentified
	{
		[field: SerializeField]
		public IdentifiedProperty<LocationDescription> Location { get; private set; }

		[field: SerializeField]
		public SurfaceTypeViewDescriptions ViewDescriptions { get; private set; }

		public string Id
		{
			get
			{
				return null;
			}
		}
	}
}
