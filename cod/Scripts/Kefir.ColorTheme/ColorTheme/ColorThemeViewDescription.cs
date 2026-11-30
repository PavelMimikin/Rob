using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

namespace ColorTheme
{
	[HelpURL("https://confluence.i.kefir.games/pages/viewpage.action?pageId=156140887")]
	public class ColorThemeViewDescription : ScriptableObject, ISerializationCallbackReceiver
	{
		private static ColorThemeViewDescription _instance;

		[SerializeField]
		private List<ColorData> _colors;

		private readonly Dictionary<string, ColorData> _colorsByGuids;

		private readonly Dictionary<string, ColorData> _colorsByNames;

		public Dictionary<string, ColorData>.ValueCollection ColorsByGuild
		{
			get
			{
				return null;
			}
		}

		public Dictionary<string, ColorData>.ValueCollection ColorsByNames
		{
			get
			{
				return null;
			}
		}

		public static event Action Changed
		{
			[CompilerGenerated]
			add
			{
			}
			[CompilerGenerated]
			remove
			{
			}
		}

		public static bool TryGetInstance(out ColorThemeViewDescription instance)
		{
			instance = null;
			return false;
		}

		public bool TryGetColorByGuid(string guid, out Color color)
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			color = default(Color);
			return false;
		}

		public bool TryGetColorByName(string name, out Color color)
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			color = default(Color);
			return false;
		}

		private void OnEnable()
		{
		}

		private void OnDisable()
		{
		}

		public void OnBeforeSerialize()
		{
		}

		public void OnAfterDeserialize()
		{
		}
	}
}
