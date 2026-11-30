using AK.Wwise;
using Core;
using Models.References.Barter;
using UnityEngine;

namespace Game.Battle.Entities.Trader
{
	public class BarterTraderViewDescriptions : ViewDescriptions<BarterTraderDescription, BarterTraderViewDescription>
	{
		[field: SerializeField]
		public Event OpenBarterSound { get; private set; }

		[field: SerializeField]
		public Event CloseBarterSound { get; private set; }
	}
}
