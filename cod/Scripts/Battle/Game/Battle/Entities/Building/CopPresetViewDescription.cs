using System;
using Core;
using Framework.Core.Identified;
using Models.References.Cop;
using UnityEngine;
using UnityEngine.Localization;

namespace Game.Battle.Entities.Building
{
	[Serializable]
	public class CopPresetViewDescription : IIdentified
	{
		[field: SerializeField]
		public IdentifiedProperty<CopPresetDescription> Identified { get; private set; }

		public string Id
		{
			get
			{
				return null;
			}
		}

		[field: SerializeField]
		public LocalizedString PresetName { get; private set; }
	}
}
