using System.Collections.Generic;
using UI;
using UnityEngine;

namespace Game.Global.Localization
{
	public class LocaleIdentifiersLocalization : ScriptableObject, ISerializationCallbackReceiver
	{
		[SerializeField]
		private LocaleIdentifierLocalization[] _localizations;

		private readonly Dictionary<string, Text> _dictionary;

		public Text this[string identifier]
		{
			get
			{
				return null;
			}
		}

		public void OnBeforeSerialize()
		{
		}

		public void OnAfterDeserialize()
		{
		}
	}
}
