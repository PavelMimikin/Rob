using System;
using Content.ContentWrappers;
using Core;
using Framework.Core.Identified;
using Models.References.CargoProductionWorkbench;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.Localization;

namespace Game.Battle.SettlementBuilder.CargoProductionWorkbench
{
	[Serializable]
	public class CargoProductionWorkbenchViewDescription : IIdentified, ISerializationCallbackReceiver, ILoadedContentScope
	{
		[HideInInspector]
		[SerializeField]
		private string _id;

		[SerializeField]
		private AssetReference _prefab;

		[field: SerializeField]
		public IdentifiedProperty<CargoProductionWorkbenchDescription> Identified { get; private set; }

		public string Id
		{
			get
			{
				return null;
			}
		}

		[field: SerializeField]
		public LocalizedString Name { get; private set; }

		public ILoadedContent[] Content { get; private set; }

		public LoadedComponentContent<CargoProductionWorkbenchView> Workbench { get; private set; }

		public void OnBeforeSerialize()
		{
		}

		public void OnAfterDeserialize()
		{
		}
	}
}
