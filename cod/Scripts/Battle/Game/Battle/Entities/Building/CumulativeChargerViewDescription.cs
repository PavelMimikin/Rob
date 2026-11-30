using System;
using AK.Wwise;
using Core;
using Framework.Core.Identified;
using Models.References.CumulativeObjects;
using UnityEngine;
using UnityEngine.Localization;

namespace Game.Battle.Entities.Building
{
	[Serializable]
	public class CumulativeChargerViewDescription : IIdentified
	{
		[field: SerializeField]
		public IdentifiedProperty<CumulativeChargerDescription> Identified { get; private set; }

		public string Id
		{
			get
			{
				return null;
			}
		}

		[field: SerializeField]
		public LocalizedString Name { get; private set; }

		[field: SerializeField]
		public LocalizedString ActionTip { get; private set; }

		[field: SerializeField]
		[field: Tooltip("Optional")]
		public Event ChargingEvent { get; private set; }

		[field: SerializeField]
		[field: Tooltip("Optional")]
		public Event ChargeFinishEvent { get; private set; }
	}
}
