using System;
using System.Runtime.CompilerServices;
using Content.ContentWrappers;
using Core;
using Framework.Core.Identified;
using Models.References.ShopPack;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.Localization;

namespace Game.Global.SkinCenter.ViewDescriptions;

[Serializable]
public class SkinCenterShopPacksViewDescription : IIdentified, ISerializationCallbackReceiver
{
	[Serializable]
	public class GradientData
	{
		[field: ColorUsage(true, true)]
		[field: SerializeField]
		public Color LeftColor
		{
			[CompilerGenerated]
			get
			{
				//IL_0001: Unknown result type (might be due to invalid IL or missing references)
				return field;
			}
			[CompilerGenerated]
			private set
			{
				//IL_0001: Unknown result type (might be due to invalid IL or missing references)
				//IL_0002: Unknown result type (might be due to invalid IL or missing references)
				field = value;
			}
		}

		[field: SerializeField]
		public float LeftArea { get; private set; }

		[field: SerializeField]
		public Vector2 LeftPosition
		{
			[CompilerGenerated]
			get
			{
				//IL_0001: Unknown result type (might be due to invalid IL or missing references)
				return field;
			}
			[CompilerGenerated]
			private set
			{
				//IL_0001: Unknown result type (might be due to invalid IL or missing references)
				//IL_0002: Unknown result type (might be due to invalid IL or missing references)
				field = value;
			}
		}

		[field: ColorUsage(true, true)]
		[field: SerializeField]
		public Color RightColor
		{
			[CompilerGenerated]
			get
			{
				//IL_0001: Unknown result type (might be due to invalid IL or missing references)
				return field;
			}
			[CompilerGenerated]
			private set
			{
				//IL_0001: Unknown result type (might be due to invalid IL or missing references)
				//IL_0002: Unknown result type (might be due to invalid IL or missing references)
				field = value;
			}
		}

		[field: SerializeField]
		public float RightArea { get; private set; }

		[field: SerializeField]
		public Vector2 RightPosition
		{
			[CompilerGenerated]
			get
			{
				//IL_0001: Unknown result type (might be due to invalid IL or missing references)
				return field;
			}
			[CompilerGenerated]
			private set
			{
				//IL_0001: Unknown result type (might be due to invalid IL or missing references)
				//IL_0002: Unknown result type (might be due to invalid IL or missing references)
				field = value;
			}
		}
	}

	[SerializeField]
	private AssetReferenceSprite _backgroundSprite;

	[SerializeField]
	private AssetReferenceSprite _itemSprite;

	[field: SerializeField]
	public IdentifiedProperty<ShopPackDescription> Identified { get; private set; }

	public string Id => null;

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
