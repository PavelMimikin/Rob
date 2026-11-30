using System;
using System.Runtime.CompilerServices;
using Core;
using Game.Global.Inventory;
using Models.References.Realm;
using UI;
using UnityEngine;
using UnityEngine.Localization;

namespace Game.Battle.Laptop
{
	public class LaptopViewDescriptions : ViewDescriptions<TierDescription, LaptopViewDescription>
	{
		[Serializable]
		public struct Filter
		{
			[field: SerializeField]
			public LocalizedString Title
			{
				[IsReadOnly]
				get;
				private set; }

			[field: SerializeField]
			public SubFilter[] SubFilters
			{
				[IsReadOnly]
				get;
				private set; }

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
			public Sprite Icon
			{
				[IsReadOnly]
				get;
				private set; }

			[field: SerializeField]
			public LaptopDialogView.BonusType BonusType
			{
				[IsReadOnly]
				get;
				private set; }

			[field: SerializeField]
			public InventoryItemTypeViewDescription[] Types
			{
				[IsReadOnly]
				get;
				private set; }
		}

		[Serializable]
		public class UnlockCardIconDescription
		{
			[field: SerializeField]
			public Vector2 ImageSizeDelta { get; private set; }

			[field: SerializeField]
			public Vector2 ImagePivot { get; private set; }

			[field: SerializeField]
			public Vector2 ImageAnchoredPosition { get; private set; }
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
}
