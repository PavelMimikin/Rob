using Framework.Core.Collections;
using Models.Models.Realm;
using UnityEngine;

namespace Game.Realm.Sectors
{
	public class RealmGridViewDescriptions : ScriptableObject, ISerializationCallbackReceiver
	{
		private ReadOnly.Dictionary<RealmVersion, RealmGridViewDescription> _byRealmVersion;

		[field: SerializeField]
		private RealmGridViewDescription[] Versions { get; set; }

		void ISerializationCallbackReceiver.OnBeforeSerialize()
		{
		}

		void ISerializationCallbackReceiver.OnAfterDeserialize()
		{
		}

		public RealmGridViewDescription Get(RealmVersion realmVersion)
		{
			return null;
		}
	}
}
