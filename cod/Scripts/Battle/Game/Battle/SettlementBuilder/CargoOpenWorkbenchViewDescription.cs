using System;
using Content.ContentWrappers;
using Core;
using Framework.Core.Identified;
using Models.References.CargoOpenWorkbench;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.Localization;

namespace Game.Battle.SettlementBuilder
{
	[Serializable]
	public class CargoOpenWorkbenchViewDescription : IIdentified, ISerializationCallbackReceiver, ILoadedContentScope
	{
		[HideInInspector]
		[SerializeField]
		private string _id;

		[SerializeField]
		private AssetReference _prefab;

		[field: SerializeField]
		public IdentifiedProperty<CargoOpenWorkbenchDescription> Identified { get; private set; }

		[field: SerializeField]
		public LocalizedString Name { get; private set; }

		public string Id
		{
			get
			{
				return null;
			}
		}

		public ILoadedContent[] Content { get; private set; }

		public LoadedComponentContent<CargoOpenWorkbenchView> Workbench { get; private set; }

		void ISerializationCallbackReceiver.OnBeforeSerialize()
		{
		}

		void ISerializationCallbackReceiver.OnAfterDeserialize()
		{
		}
	}
}
