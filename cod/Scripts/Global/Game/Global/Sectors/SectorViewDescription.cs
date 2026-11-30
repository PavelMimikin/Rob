using System;
using Core;
using Framework.Core.Identified;
using Models.References.Realm;
using UnityEngine;
using UnityEngine.Localization;

namespace Game.Global.Sectors
{
	[Serializable]
	public class SectorViewDescription : IIdentified
	{
		[field: SerializeField]
		public IdentifiedProperty<SectorDescription> Identified { get; private set; }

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
