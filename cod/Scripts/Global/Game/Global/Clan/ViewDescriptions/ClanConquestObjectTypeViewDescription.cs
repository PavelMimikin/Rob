using System;
using Core;
using Framework.Core.Identified;
using Models.References.ClanBattle;
using UnityEngine;
using UnityEngine.Localization;

namespace Game.Global.Clan.ViewDescriptions
{
	[Serializable]
	public class ClanConquestObjectTypeViewDescription : IIdentified
	{
		[field: SerializeField]
		public IdentifiedProperty<ClanConquestObjectTypeDescription> Identified { get; private set; }

		[field: SerializeField]
		public LocalizedString Name { get; private set; }

		[field: SerializeField]
		public LocalizedString ShortName { get; private set; }

		[field: SerializeField]
		public LocalizedString Description { get; private set; }

		[field: SerializeField]
		public Sprite ObjectIcon { get; private set; }

		public string Id
		{
			get
			{
				return null;
			}
		}
	}
}
