using Content.ContentWrappers;
using Core;
using Models.References.Roulette;
using UnityEngine;
using UnityEngine.AddressableAssets;

namespace Game.Battle.EntityModel.Roulette
{
	public class RouletteChipViewDescriptions : ViewDescriptions<RouletteChipDescription, RouletteChipViewDescription>
	{
		[SerializeField]
		private AssetReference _myChipMarkerView;

		[SerializeField]
		private AssetReference _dollyMarkerView;

		public PooledLoadedComponentContent<Transform> MyChipMarkerView { get; private set; }

		public PooledLoadedComponentContent<RouletteDollyView> DollyMarkerView { get; private set; }

		protected override void AfterDeserialize()
		{
		}
	}
}
