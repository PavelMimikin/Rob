using System.Collections.Generic;
using UnityEngine;

namespace AK.Wwise.Unity.WwiseAddressables
{
	[PreferBinarySerialization]
	public class WwiseSoundBankAsset : WwiseAsset
	{
		[SerializeField]
		public List<string> eventNames;

		[SerializeField]
		public bool isAutoBank;

		public override string GetRelativeFilePath()
		{
			return null;
		}

		public string GetName()
		{
			return null;
		}
	}
}
