using System;
using Core;
using Framework.Core.Identified;
using Models.References.Clan;
using UnityEngine;
using UnityEngine.Localization;

namespace Game.Global.Clan
{
	[Serializable]
	public class ClanLanguageViewDescription : IIdentified, ISerializationCallbackReceiver
	{
		[HideInInspector]
		[SerializeField]
		private string _id;

		[field: SerializeField]
		public IdentifiedProperty<ClanLanguageDescription> Identified { get; private set; }

		public string Id
		{
			get
			{
				return null;
			}
		}

		[field: SerializeField]
		public LocalizedString Language { get; private set; }

		public void OnBeforeSerialize()
		{
		}

		public void OnAfterDeserialize()
		{
		}
	}
}
