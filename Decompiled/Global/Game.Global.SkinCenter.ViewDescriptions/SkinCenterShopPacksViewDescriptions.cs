using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Core;
using Game.Global.Inventory.Reveal.Views;
using Game.Global.UI.Carousel;
using Game.Global.UI.SkinCenter;
using Models.References.ShopPack;
using Models.Utils.Collections;
using UI;
using UnityEngine;
using UnityEngine.Localization;

namespace Game.Global.SkinCenter.ViewDescriptions;

public class SkinCenterShopPacksViewDescriptions : ViewDescriptions<ShopPackDescription, SkinCenterShopPacksViewDescription>
{
	[Header("---Pack Preview Cell Descriptions---")]
	[SerializeField]
	private List<SkinCenterCellSizesViewDescription.CellDescriptionPair> _cellSizes;

	private readonly Dictionary<CharacterTabDescription, SkinCenterCellSizesViewDescription.CellDescription> _characterCell;

	[field: Header("---Timer Settings---")]
	[field: SerializeField]
	public int LastMinForAttentionTimer { get; private set; }

	[field: Header("---Main Menu Widget---")]
	[field: SerializeField]
	public CarouselDurations WidgetCarouselDurations { get; private set; }

	[field: SerializeField]
	public int WidgetMaxPacks { get; private set; }

	[field: Header("---Localizations---")]
	[field: SerializeField]
	public Text<Money>.ReadOnly BuyShopPackButtonText { get; private set; }

	[field: SerializeField]
	public LocalizedString TimerIsOverButtonText { get; private set; }

	[field: SerializeField]
	public LocalizedString GoToPackButtonText { get; private set; }

	[field: SerializeField]
	public LocalizedString SetPacksTimerTooltipTitle { get; private set; }

	[field: SerializeField]
	public LocalizedString SetPacksTimerTooltipDescription { get; private set; }

	[field: Header("---Layouts and Sizes---")]
	[field: SerializeField]
	public Vector2 ShopPackSquareSize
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
	public Vector2 ShopPackRectangleSize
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
	public float PackPreviewContentPadding { get; private set; }

	[field: SerializeField]
	public float PackPreviewContentSpacing { get; private set; }

	[field: SerializeField]
	public SkinCenterCellSizesViewDescription.CellDescription EmotionsCell { get; private set; }

	[field: SerializeField]
	public SkinCenterCellSizesViewDescription.CellDescription CarCell { get; private set; }

	[field: SerializeField]
	public SkinCenterCellSizesViewDescription.CellDescription HelicopterCell { get; private set; }

	[field: SerializeField]
	public SkinCenterCellSizesViewDescription.CellDescription WeaponCell { get; private set; }

	[field: SerializeField]
	public SkinCenterCellSizesViewDescription.CellDescription WeaponHandgunCell { get; private set; }

	[field: SerializeField]
	public SkinCenterCellSizesViewDescription.CellDescription CryptoCoinsCell { get; private set; }

	public ReadOnlyDictionaryNonAlloc<CharacterTabDescription, SkinCenterCellSizesViewDescription.CellDescription> CellSizes { get; private set; }

	[field: Header("---Other Settings---")]
	[field: SerializeField]
	public Shader MultiGradientShader { get; private set; }

	[field: SerializeField]
	public Material RevealShineFxMat { get; private set; }

	[field: SerializeField]
	public RevealShineFxSettings RevealShineFxSettings { get; private set; }

	[field: SerializeField]
	public Material PreviewBackgroundBlurMat { get; private set; }

	protected override void AfterDeserialize()
	{
	}
}
