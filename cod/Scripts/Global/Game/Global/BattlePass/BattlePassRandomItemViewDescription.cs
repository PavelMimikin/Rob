using System;
using Core;
using Framework.Core.Identified;
using Models.References.BattlePass;
using Models.References.Inventory;
using UnityEngine;
using UnityEngine.Localization;

namespace Game.Global.BattlePass
{
	[Serializable]
	public class BattlePassRandomItemViewDescription : IIdentified
	{
		[field: SerializeField]
		public IdentifiedProperty<BattlePassRandomItemDescription> Identified { get; private set; }

		[field: SerializeField]
		public Sprite Icon { get; private set; }

		[field: SerializeField]
		public RarityItem Rarity { get; private set; }

		[field: SerializeField]
		public LocalizedString Name { get; private set; }

		[field: SerializeField]
		public LocalizedString Description { get; private set; }

		public string Id
		{
			get
			{
				return null;
			}
		}
	}
}
