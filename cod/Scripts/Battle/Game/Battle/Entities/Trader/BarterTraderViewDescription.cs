using System;
using Core;
using Framework.Core.Identified;
using Models.References.Barter;
using UnityEngine;
using UnityEngine.Localization;

namespace Game.Battle.Entities.Trader
{
	[Serializable]
	public class BarterTraderViewDescription : IIdentified
	{
		public string Id
		{
			get
			{
				return null;
			}
		}

		[field: SerializeField]
		public IdentifiedProperty<BarterTraderDescription> Identified { get; private set; }

		[field: SerializeField]
		public LocalizedString TargetBarterName { get; private set; }

		[field: SerializeField]
		public LocalizedString TargetOpenBarterDialogHint { get; private set; }
	}
}
