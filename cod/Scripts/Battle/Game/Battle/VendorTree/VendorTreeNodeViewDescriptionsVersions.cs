using Framework.Core.Collections;
using Models.Models.Realm;
using UI;
using UnityEngine;

namespace Game.Battle.VendorTree
{
	public class VendorTreeNodeViewDescriptionsVersions : ScriptableObject, ISerializationCallbackReceiver
	{
		[field: SerializeField]
		private VendorTreeNodeViewDescriptions[] Versions { get; set; }

		[field: SerializeField]
		public Text UnlockButtonLocalize { get; private set; }

		[field: SerializeField]
		public Text<Money, string>.ReadOnly UnlockWithCoinsButtonLocalize { get; private set; }

		[field: SerializeField]
		public Text LockedByLocation { get; private set; }

		[field: SerializeField]
		public Text LockedByPlayerPosition { get; private set; }

		[field: SerializeField]
		public Text LockedByCharacterState { get; private set; }

		[field: SerializeField]
		public Text LockedByRaidLock { get; private set; }

		[field: SerializeField]
		public Text CostTooltipLabel { get; private set; }

		[field: SerializeField]
		public Text UnknownItemName { get; private set; }

		[field: SerializeField]
		public Text UnknownItemDescription { get; private set; }

		[field: SerializeField]
		public Text<int>.ReadOnly LockedByImprisonmentYears { get; private set; }

		[field: SerializeField]
		public Text<string>.ReadOnly NodeAvailableNotification { get; private set; }

		public ReadOnly.Dictionary<RealmVersion, VendorTreeNodeViewDescriptions> VersionsByRealmVersion { get; private set; }

		void ISerializationCallbackReceiver.OnBeforeSerialize()
		{
		}

		void ISerializationCallbackReceiver.OnAfterDeserialize()
		{
		}
	}
}
