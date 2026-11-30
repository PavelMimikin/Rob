using System;
using Core;
using Framework.Core.Identified;
using Models.References.Clan;
using UnityEngine;

namespace Game.Global.Clan
{
	[Serializable]
	public class ClanEmblemViewDescription : IIdentified, ISerializationCallbackReceiver
	{
		[HideInInspector]
		[SerializeField]
		private string _id;

		[field: SerializeField]
		public IdentifiedProperty<ClanEmblemDescription> Identified { get; private set; }

		public string Id
		{
			get
			{
				return null;
			}
		}

		[field: SerializeField]
		public Sprite Emblem { get; private set; }

		[field: SerializeField]
		public Material EmblemMaterial { get; private set; }

		public void OnBeforeSerialize()
		{
		}

		public void OnAfterDeserialize()
		{
		}
	}
}
