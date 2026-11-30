using System;
using System.Collections.Generic;
using UI;
using UnityEngine;
using UnityEngine.Localization;

namespace Game.Global
{
	public class RegionNamesViewDescription : ScriptableObject, ISerializationCallbackReceiver
	{
		[Serializable]
		private class RegionName
		{
			[SerializeField]
			public string _id;

			[SerializeField]
			public LocalizedString _name;
		}

		[SerializeField]
		private List<RegionName> _regionNames;

		[SerializeField]
		private LocalizedString _fallback;

		private readonly Dictionary<string, LocalizedString> _dictionary;

		[field: SerializeField]
		public Text<LocalizedString, string, string>.ReadOnly DropdownRegionTextTemplate { get; private set; }

		public LocalizedString GetName(string regionId)
		{
			return null;
		}

		void ISerializationCallbackReceiver.OnBeforeSerialize()
		{
		}

		void ISerializationCallbackReceiver.OnAfterDeserialize()
		{
		}
	}
}
