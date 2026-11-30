using System;
using AK.Wwise;
using Core;
using Framework.Core.Identified;
using Models.References.LootNode;
using UnityEngine;
using UnityEngine.Localization;

namespace Game.Battle.Entities.Building
{
	[Serializable]
	public class LootNodeViewDescription : IIdentified, ISerializationCallbackReceiver
	{
		[field: SerializeField]
		public IdentifiedProperty<LootNodeDescription> Identified { get; private set; }

		public string Id
		{
			get
			{
				return null;
			}
		}

		[field: SerializeField]
		public LocalizedString Name { get; private set; }

		[field: SerializeField]
		public LocalizedString ActionTip { get; private set; }

		[field: SerializeField]
		public bool IsSmallTarget { get; private set; }

		[field: SerializeField]
		[field: Tooltip("Optional")]
		public Switch UnlockSwitch { get; private set; }

		[field: SerializeField]
		[field: Tooltip("Optional")]
		public Event OpenAfterUnlockEvent { get; private set; }

		void ISerializationCallbackReceiver.OnBeforeSerialize()
		{
		}

		void ISerializationCallbackReceiver.OnAfterDeserialize()
		{
		}
	}
}
