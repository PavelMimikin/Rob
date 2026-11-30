using System;
using Core;
using Framework.Core.Identified;
using Models.References.Clan;
using UnityEngine;
using UnityEngine.Localization;

namespace Game.Global.Clan
{
	[Serializable]
	public class ClanRankViewDescription : IIdentified, ISerializationCallbackReceiver
	{
		[HideInInspector]
		[SerializeField]
		private string _id;

		[field: SerializeField]
		public IdentifiedProperty<ClanRankDescription> Identified { get; private set; }

		public string Id
		{
			get
			{
				return null;
			}
		}

		[field: SerializeField]
		public LocalizedString IconName { get; private set; }

		[field: SerializeField]
		public LocalizedString Name { get; private set; }

		[field: SerializeField]
		public LocalizedString Icon { get; private set; }

		[field: SerializeField]
		public string Pictogram { get; private set; }

		public void OnBeforeSerialize()
		{
		}

		public void OnAfterDeserialize()
		{
		}
	}
}
