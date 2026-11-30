using System;
using Content.ContentWrappers;
using Core;
using Framework.Core.Identified;
using Models.References.ShopPack;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.Localization;

namespace Game.Global.SkinCenter.ViewDescriptions
{
	[Serializable]
	public class SkinCenterShopPacksViewDescription : IIdentified, ISerializationCallbackReceiver
	{
		[Serializable]
		public class GradientData
		{
			[field: ColorUsage(true, true)]
			[field: SerializeField]
			public Color LeftColor { get; private set; }

			[field: SerializeField]
			public float LeftArea { get; private set; }

			[field: SerializeField]
			public Vector2 LeftPosition { get; private set; }

			[field: ColorUsage(true, true)]
			[field: SerializeField]
			public Color RightColor { get; private set; }

			[field: SerializeField]
			public float RightArea { get; private set; }

			[field: SerializeField]
			public Vector2 RightPosition { get; private set; }
		}

		[SerializeField]
		private AssetReferenceSprite _backgroundSprite;

		[SerializeField]
		private AssetReferenceSprite _itemSprite;

		[field: SerializeField]
		public IdentifiedProperty<ShopPackDescription> Identified { get; private set; }

		public string Id
		{
			get
			{
				return null;
			}
		}

		[field: SerializeField]
		public LocalizedString Header { get; private set; }

		[field: SerializeField]
		public LocalizedString Description { get; private set; }

		[field: SerializeField]
		public GradientData Gradient { get; private set; }

		public ILoadedContent<Sprite> BackgroundSprite { get; private set; }

		public ILoadedContent<Sprite> ItemSprite { get; private set; }

		public void OnBeforeSerialize()
		{
		}

		public void OnAfterDeserialize()
		{
		}
	}
}
