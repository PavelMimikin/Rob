using System;
using AK.Wwise;
using Content.ContentWrappers;
using Core;
using Framework.Core.Identified;
using Game.Battle.Entities.Building.Views;
using Models.References.LootObject;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.Localization;

namespace Game.Battle.LootObject
{
	[Serializable]
	public class LootObjectViewDescription : IIdentified, ISerializationCallbackReceiver, ILoadedContentScope
	{
		[SerializeField]
		private AssetReference _lootObjectView;

		[SerializeField]
		private string _pictogram;

		[field: SerializeField]
		public IdentifiedProperty<LootObjectItemDescription> Identified { get; private set; }

		[field: SerializeField]
		public Switch TakeLootSwitch { get; private set; }

		[field: SerializeField]
		public bool IsBigObject { get; private set; }

		[field: SerializeField]
		public LocalizedString SpecialTakeActionName { get; private set; }

		public string Id
		{
			get
			{
				return null;
			}
		}

		public ILoadedContent[] Content { get; private set; }

		public LoadedComponentContent<LootObjectView> LootObjectView { get; private set; }

		public string Pictogram { get; private set; }

		void ISerializationCallbackReceiver.OnBeforeSerialize()
		{
		}

		void ISerializationCallbackReceiver.OnAfterDeserialize()
		{
		}
	}
}
