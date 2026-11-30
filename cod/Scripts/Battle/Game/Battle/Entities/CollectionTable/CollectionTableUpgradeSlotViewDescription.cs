using System;
using Core;
using Framework.Core.Identified;
using Game.Battle.Builder;
using Models.References.Collection;
using UI;
using UnityEngine;

namespace Game.Battle.Entities.CollectionTable
{
	[Serializable]
	public class CollectionTableUpgradeSlotViewDescription : IIdentified, ISerializationCallbackReceiver
	{
		[HideInInspector]
		[SerializeField]
		private string _id;

		[field: SerializeField]
		public IdentifiedProperty<CollectionTableUpgradeSlotDescription> Identified { get; private set; }

		public string Id
		{
			get
			{
				return null;
			}
		}

		[field: SerializeField]
		public Text Description { get; private set; }

		[field: SerializeField]
		public BuilderSlotViewDescription SlotView { get; private set; }

		void ISerializationCallbackReceiver.OnBeforeSerialize()
		{
		}

		void ISerializationCallbackReceiver.OnAfterDeserialize()
		{
		}
	}
}
