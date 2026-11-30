using System;
using Content.ContentWrappers;
using Core;
using Framework.Core.Identified;
using Models.References.Tattoo;
using UI;
using UnityEngine;
using UnityEngine.AddressableAssets;

namespace Game.Global.Prison
{
	[Serializable]
	public class TattooViewDescription : IIdentified, ISerializationCallbackReceiver
	{
		[HideInInspector]
		[SerializeField]
		private string _id;

		[SerializeField]
		private AssetReferenceSprite _icon;

		[field: SerializeField]
		public IdentifiedProperty<TattooDescription> Identified { get; private set; }

		public string Id
		{
			get
			{
				return null;
			}
		}

		[field: SerializeField]
		public Text Name { get; private set; }

		public NotInstantiateLoadedContent<Sprite> Icon { get; private set; }

		public void OnBeforeSerialize()
		{
		}

		public void OnAfterDeserialize()
		{
		}
	}
}
