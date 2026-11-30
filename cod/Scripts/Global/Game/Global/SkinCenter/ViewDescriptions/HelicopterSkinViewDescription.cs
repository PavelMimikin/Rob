using System;
using Content.ContentWrappers;
using Core;
using Framework.Core.Identified;
using Game.Global.SkinCenter.Scene;
using Game.Global.SkinCenter.ViewDescriptions.Base;
using Game.Global.UI.SkinCenter;
using Models.References.Character.Customizer;
using Models.References.Helicopter;
using Models.References.Inventory;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.Localization;

namespace Game.Global.SkinCenter.ViewDescriptions
{
	[Serializable]
	public class HelicopterSkinViewDescription : ISerializationCallbackReceiver, ISkinCenterCellViewDescription, IIdentified, ILoadedContentScope
	{
		[SerializeField]
		private AssetReferenceT<GameObject> _decorativeVehicleView;

		[SerializeField]
		private AssetReferenceSprite _icon;

		[field: SerializeField]
		public IdentifiedProperty<HelicopterDescription> Identified { get; private set; }

		public string Id
		{
			get
			{
				return null;
			}
		}

		public bool Empty
		{
			get
			{
				return false;
			}
		}

		[field: SerializeField]
		public RarityItem Rare { get; private set; }

		[field: SerializeField]
		public LocalizedString HelicopterName { get; private set; }

		[field: SerializeField]
		public LocalizedString Name { get; private set; }

		[field: SerializeField]
		public LocalizedString Description { get; private set; }

		[field: SerializeField]
		public SkinCenterVehicleCameraType CameraType { get; private set; }

		[field: SerializeField]
		public Sprite KeysSprite { get; private set; }

		public LoadedComponentContent<SkinCenterDecorativeHelicopterView> DecorativeVehicleView { get; private set; }

		public NotInstantiateLoadedContent<Sprite> Sprite { get; private set; }

		public ILoadedContent[] Content { get; private set; }

		public LoadedContent<Sprite> GetIconBySexData(CharacterSexDescription sexData)
		{
			return null;
		}

		public bool CanInteractWithSkin()
		{
			return false;
		}

		public void OnBeforeSerialize()
		{
		}

		public void OnAfterDeserialize()
		{
		}
	}
}
