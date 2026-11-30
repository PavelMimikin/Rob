using System;
using AK.Wwise;
using Core;
using Framework.Core.Identified;
using Models.References.Radio;
using UnityEngine;
using UnityEngine.Localization;

namespace Game.Battle.Radio
{
	[Serializable]
	public class RadioStationViewDescription : IIdentified
	{
		[field: SerializeField]
		public IdentifiedProperty<RadioStationDescription> Identified { get; private set; }

		public string Id
		{
			get
			{
				return null;
			}
		}

		[field: SerializeField]
		public Switch WwiseSwitch { get; private set; }

		[field: SerializeField]
		public Sprite Icon { get; private set; }

		[field: SerializeField]
		public LocalizedString Name { get; private set; }
	}
}
