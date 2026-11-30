using System;
using AK.Wwise;
using Core;
using Framework.Core.Identified;
using Models.References.SecurityPanel;
using UnityEngine;
using UnityEngine.Localization;

namespace Game.Battle
{
	[Serializable]
	public class SecurityPanelViewDescription : IIdentified
	{
		[field: SerializeField]
		public IdentifiedProperty<SecurityPanelDescription> Identified { get; private set; }

		[field: SerializeField]
		public SecurityPanelType SecurityPanelType { get; private set; }

		[field: SerializeField]
		public Switch HackSwitch { get; private set; }

		[field: SerializeField]
		public Switch RepairSwitch { get; private set; }

		[field: SerializeField]
		public LocalizedString Name { get; private set; }

		public string Id
		{
			get
			{
				return null;
			}
		}
	}
}
