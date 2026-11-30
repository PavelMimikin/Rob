using System;
using Core;
using Framework.Core.Identified;
using Models.References;
using UnityEngine;

namespace Game.Global.Offers
{
	[Serializable]
	public class CryptoCoinsPackViewDescription : IIdentified
	{
		[field: SerializeField]
		public IdentifiedProperty<CryptoCoinsPackDescription> Identified { get; private set; }

		[field: SerializeField]
		public Sprite Image { get; private set; }

		[field: SerializeField]
		public Sprite PurchaseDeliveredIcon { get; private set; }

		public string Id
		{
			get
			{
				return null;
			}
		}
	}
}
