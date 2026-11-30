using Content.ContentWrappers;
using Game.Battle.Entities.Cargo.Views;
using Game.Battle.EntityModel.Cargo;
using Kefir.InspectorAttributes;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.Localization;

namespace Game.Battle.Entities.Cargo
{
	[CreateAssetMenu(fileName = "CargoViewConfiguration", menuName = "ScriptableObjects/ViewDescription/CargoViewConfiguration")]
	public class CargoViewConfiguration : ScriptableObject, ISerializationCallbackReceiver, ILoadedContentScope
	{
		[SerializeField]
		private AssetReference _groundPrefab;

		[SerializeField]
		private AssetReference _shelvingPrefab;

		[SerializeField]
		private AssetReference _handPrefab;

		[SerializeField]
		[TooltipIcon("Если не указано, то будет использовано handPrefab", null)]
		private AssetReference _leftHandPrefab;

		[SerializeField]
		private AssetReferenceT<GameObject> _breakVfx;

		[field: SerializeField]
		public Sprite CargoImage { get; private set; }

		[field: SerializeField]
		public LocalizedString Name { get; private set; }

		[field: SerializeField]
		public LocalizedString Description { get; private set; }

		[field: SerializeField]
		public LocalizedString Type { get; private set; }

		public PooledLoadedComponentContent<CargoView> GroundView { get; private set; }

		public PooledLoadedComponentContent<CargoView> CargoOnShelvingView { get; private set; }

		public PooledLoadedComponentContent<CargoHandView> CargoRightHandView { get; private set; }

		public PooledLoadedComponentContent<CargoHandView> CargoLeftHandView { get; private set; }

		public PooledLoadedComponentContent<CargoBreakVfxView> BreakVfx { get; private set; }

		public ILoadedContent[] Content { get; private set; }

		public void OnBeforeSerialize()
		{
		}

		public void OnAfterDeserialize()
		{
		}

		private bool HasAsset(AssetReference asset)
		{
			return false;
		}
	}
}
