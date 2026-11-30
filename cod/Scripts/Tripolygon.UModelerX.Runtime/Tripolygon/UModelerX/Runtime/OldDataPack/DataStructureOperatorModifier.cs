using UnityEngine;

namespace Tripolygon.UModelerX.Runtime.OldDataPack
{
	public abstract class DataStructureOperatorModifier : ScriptableObject
	{
		[SerializeField]
		public bool isEnabled;

		[SerializeField]
		public bool isObjectMode;

		[SerializeField]
		public string modifierID;

		[SerializeField]
		public EdBuildVersion buildVersion;

		[SerializeField]
		public EdBuildVersion inBuildVersion;

		public abstract void Deserialize(UMXModifier modifier);
	}
}
