using System;
using System.Runtime.CompilerServices;
using Core;
using Game.Global.Inventory;
using Models.References.Realm;
using UI;
using UnityEngine;
using UnityEngine.Localization;

namespace Game.Battle.Laptop;

public class LaptopViewDescriptions : ViewDescriptions<TierDescription, LaptopViewDescription>
{
	[Serializable]
	public struct Filter
	{
		[field: SerializeField]
		public LocalizedString Title { get; private set; }

		[field: SerializeField]
		public SubFilter[] SubFilters { get; private set; }

		public ref SubFilter this[int index]
		{
			get
			{
				throw null;
			}
		}
	}

	[Serializable]
	public struct SubFilter
	{
		[field: SerializeField]
		public Sprite Icon { get; private set; }

		[field: SerializeField]
		public LaptopDialogView.BonusType BonusType { get; private set; }

		[field: SerializeField]
		public InventoryItemTypeViewDescription[] Types { get; private set; }
	}

	[Serializable]
	public class UnlockCardIconDescription
	{
		[field: SerializeField]
		public Vector2 ImageSizeDelta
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
		public Vector2 ImagePivot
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
		public Vector2 ImageAnchoredPosition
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
	public Filter[] Filters;

	[field: SerializeField]
	public LocalizedString ItemWithOutTierTitle { get; private set; }

	[field: SerializeField]
	public float DirtyCashCountUpdateInterval { get; private set; }

	[field: SerializeField]
	public Text<Money>.ReadOnly UnlockCardDescription { get; private set; }

	[field: SerializeField]
	public Text<Money>.ReadOnly UnlockCardButton { get; private set; }

	[field: SerializeField]
	public UnlockCardIconDescription UnlockCardIcon { get; private set; }
}
