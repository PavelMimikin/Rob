using AK.Wwise;
using Core;
using Models.References.LootNode;
using UnityEngine;

namespace Game.Battle.Entities.Building
{
	public class LootNodeViewDescriptions : ViewDescriptions<LootNodeDescription, LootNodeViewDescription>
	{
		[field: SerializeField]
		public Event OpenAfterUnlockEvent { get; private set; }
	}
}
