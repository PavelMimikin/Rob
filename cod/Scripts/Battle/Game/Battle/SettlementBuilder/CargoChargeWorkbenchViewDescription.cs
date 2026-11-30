using System;
using Content.ContentWrappers;
using Core;
using Framework.Core.Identified;
using Game.Battle.Map;
using Kefir.InspectorAttributes;
using Models.References.CargoChargeWorkbench;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.Localization;
using UnityEngine.UIElements;

namespace Game.Battle.SettlementBuilder
{
	[Serializable]
	public class CargoChargeWorkbenchViewDescription : IIdentified, ISerializationCallbackReceiver, ILoadedContentScope
	{
		[HideInInspector]
		[SerializeField]
		private string _id;

		[SerializeField]
		private AssetReference _prefab;

		[field: SerializeField]
		public IdentifiedProperty<CargoChargeWorkbenchDescription> Identified { get; private set; }

		[field: SerializeField]
		public LocalizedString Name { get; private set; }

		[field: SerializeField]
		[field: TooltipIcon("Локализация на продолжительное действие во время сбора награды", null)]
		public LocalizedString CollectChargedCargoRewardProcess { get; private set; }

		[field: SerializeField]
		[field: TooltipIcon("Локализация на действие сбора награды", null)]
		public LocalizedString CollectChargedCargoRewardAction { get; private set; }

		public string Id
		{
			get
			{
				return null;
			}
		}

		public ILoadedContent[] Content { get; private set; }

		[field: SerializeField]
		[field: FilterEnumField]
		public MapMarkerType IdleMarker { get; private set; }

		[field: SerializeField]
		[field: FilterEnumField]
		public MapMarkerType WorkingMarker { get; private set; }

		[field: SerializeField]
		[field: FilterEnumField]
		public MapMarkerType DoneMarker { get; private set; }

		public LoadedComponentContent<CargoChargeWorkbenchView> Workbench { get; private set; }

		void ISerializationCallbackReceiver.OnBeforeSerialize()
		{
		}

		void ISerializationCallbackReceiver.OnAfterDeserialize()
		{
		}
	}
}
