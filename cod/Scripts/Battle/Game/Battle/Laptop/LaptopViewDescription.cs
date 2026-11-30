using System;
using Core;
using Framework.Core.Identified;
using Models.References.Realm;
using UnityEngine;
using UnityEngine.Localization;

namespace Game.Battle.Laptop
{
	[Serializable]
	public class LaptopViewDescription : IIdentified
	{
		[SerializeField]
		public LocalizedString Title;

		[SerializeField]
		public LocalizedString Description;

		[field: SerializeField]
		public IdentifiedProperty<TierDescription> Identified { get; private set; }

		public string Id
		{
			get
			{
				return null;
			}
		}
	}
}
