using System;
using Core;
using Framework.Core.Identified;
using Models.References.Realm;
using UI;
using UnityEngine;

namespace Game.Realm.Sectors
{
	[Serializable]
	public class TierViewDescription : IIdentified
	{
		[field: SerializeField]
		public IdentifiedProperty<TierDescription> Identified { get; private set; }

		[field: SerializeField]
		public string Symbol { get; private set; }

		[field: SerializeField]
		public Text SymbolLabel { get; private set; }

		[field: SerializeField]
		public Text SettlementDescription { get; private set; }

		[field: SerializeField]
		public Text SettlementBonusDescription { get; private set; }

		[field: SerializeField]
		public Sprite SettlementCardSprite { get; private set; }

		public string Id
		{
			get
			{
				return null;
			}
		}
	}
}
