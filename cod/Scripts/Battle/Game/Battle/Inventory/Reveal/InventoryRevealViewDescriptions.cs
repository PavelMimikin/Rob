using System;
using System.Collections.Generic;
using AK.Wwise;
using ColorTheme;
using Framework.Core.Collections;
using Game.Global.Inventory.Reveal.Views;
using Models.References.Inventory;
using UnityEngine;

namespace Game.Battle.Inventory.Reveal
{
	public class InventoryRevealViewDescriptions : ScriptableObject, ISerializationCallbackReceiver
	{
		[Serializable]
		public class RevealViewDescription
		{
			[field: SerializeField]
			public Event Sound { get; private set; }

			[field: SerializeField]
			public RevealShineFxSettings ShineSettings { get; set; }

			[field: SerializeField]
			public IconRevealFxSettings IconRevealSettings { get; set; }
		}

		[Serializable]
		private struct Pair : ISerializationCallbackReceiver
		{
			[HideInInspector]
			[SerializeField]
			private string _id;

			public RarityItem Rarity;

			public RevealViewDescription Description;

			public void OnBeforeSerialize()
			{
			}

			public void OnAfterDeserialize()
			{
			}
		}

		[SerializeField]
		private List<Pair> _list;

		private ReadOnly.Dictionary<RarityItem, RevealViewDescription> _dictionary;

		[Header("---Background Settings---")]
		[field: SerializeField]
		public Sprite HideBackgroundSprite { get; private set; }

		[field: SerializeField]
		public PaletteColor ScanBackgroundColor { get; private set; }

		[field: SerializeField]
		public PaletteColor PreviewBackgroundColor { get; private set; }

		[Header("---Materials Settings---")]
		[field: SerializeField]
		public Material RevealShineFxMaterial { get; private set; }

		[field: SerializeField]
		public Material RevealIconFxMaterial { get; private set; }

		[Header("---Other Settings---")]
		[field: SerializeField]
		public Event RevealingEvent { get; private set; }

		[field: SerializeField]
		[field: Space(10f)]
		public float TimeToOneCellBorder { get; private set; }

		public RevealViewDescription this[RarityItem rarity]
		{
			get
			{
				return null;
			}
		}

		void ISerializationCallbackReceiver.OnBeforeSerialize()
		{
		}

		void ISerializationCallbackReceiver.OnAfterDeserialize()
		{
		}
	}
}
