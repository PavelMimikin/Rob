using AK.Wwise;
using Core;
using Models.References.CumulativeObjects;
using UnityEngine;

namespace Game.Battle.Entities.Building
{
	public class CumulativeChargerViewDescriptions : ViewDescriptions<CumulativeChargerDescription, CumulativeChargerViewDescription>
	{
		[field: SerializeField]
		public Switch WwiseSwitch { get; private set; }
	}
}
