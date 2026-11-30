using AK.Wwise;
using Core;
using Models.References.Shelving;
using UnityEngine;

namespace Game.Battle.Entities.Shelving
{
	public class ShelvingViewDescriptions : ViewDescriptions<ShelvingDescription, ShelvingViewDescription>
	{
		[field: SerializeField]
		public Event PutCargoOnShelving { get; private set; }
	}
}
