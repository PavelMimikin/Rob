using System;
using ColorTheme;
using UnityEngine;

namespace Game.Global.UserColor
{
	[Serializable]
	public class UserColorViewDescription : ISerializationCallbackReceiver
	{
		[SerializeField]
		[HideInInspector]
		private string _id;

		[field: SerializeField]
		public UserColorType Type { get; private set; }

		[field: SerializeField]
		public PaletteColor Color { get; private set; }

		public void OnBeforeSerialize()
		{
		}

		public void OnAfterDeserialize()
		{
		}
	}
}
