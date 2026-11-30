using System;
using Core;
using Framework.Core.Identified;
using Game.Battle.Map;
using Models.References.Location.LocationTraders;
using UnityEngine;
using UnityEngine.UIElements;

namespace Game.Battle.Entities.VigilantNPC
{
	[Serializable]
	public class NpcViewDescription : IIdentified
	{
		[field: SerializeField]
		public IdentifiedProperty<NPCDescription> Identified { get; private set; }

		[field: SerializeField]
		[field: FilterEnumField]
		public MapMarkerType MapMarkerType { get; private set; }

		public string Id
		{
			get
			{
				return null;
			}
		}
	}
}
