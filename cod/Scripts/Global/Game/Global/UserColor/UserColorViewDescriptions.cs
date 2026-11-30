using System.Collections.Generic;
using ColorTheme;
using UnityEngine;

namespace Game.Global.UserColor
{
	[CreateAssetMenu(fileName = "UserColorViewDescriptions", menuName = "ScriptableObjects/UserColorViewDescriptions", order = 0)]
	public class UserColorViewDescriptions : ScriptableObject, ISerializationCallbackReceiver
	{
		private readonly Dictionary<UserColorType, PaletteColor> _colorsByTypes;

		[field: SerializeField]
		private UserColorViewDescription[] Colors { get; set; }

		public PaletteColor this[UserColorType type]
		{
			get
			{
				return null;
			}
		}

		public PaletteColor GetByParty(int index)
		{
			return null;
		}

		public void OnBeforeSerialize()
		{
		}

		public void OnAfterDeserialize()
		{
		}
	}
}
