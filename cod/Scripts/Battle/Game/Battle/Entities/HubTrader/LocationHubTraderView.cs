using Game.Battle.EntityModel.CharacterLaunderer;
using Game.Battle.EntityModel.Plot;
using Game.Battle.Target;
using UnityEngine;

namespace Game.Battle.Entities.HubTrader
{
	public class LocationHubTraderView : MonoBehaviour
	{
		[field: SerializeField]
		public TargetObjectView TargetObjectView { get; private set; }

		[field: SerializeField]
		public LaptopView TargetLaptopView { get; private set; }

		[field: SerializeField]
		public CharacterLaundererView TargetLaundererView { get; private set; }
	}
}
