using System;
using UnityEngine;

namespace ColorTheme
{
	[Serializable]
	public class PaletteColor : ISerializationCallbackReceiver, IEquatable<PaletteColor>
	{
		[SerializeField]
		public string Guid;

		[SerializeField]
		public Color OriginalColor;

		[SerializeField]
		public bool IsColorsDifferent;

		[SerializeField]
		public float Alpha;

		[SerializeField]
		public bool IsOverrideAlpha;

		private Color? _cachedColor;

		public Color Color
		{
			get
			{
				//IL_0002: Unknown result type (might be due to invalid IL or missing references)
				//IL_0008: Unknown result type (might be due to invalid IL or missing references)
				return default(Color);
			}
		}

		public void OnBeforeSerialize()
		{
		}

		public void OnAfterDeserialize()
		{
		}

		public string ToHtmlStringRGBA()
		{
			return null;
		}

		public void ClearCache()
		{
		}

		public bool Equals(PaletteColor other)
		{
			return false;
		}

		public override bool Equals(object obj)
		{
			return false;
		}

		public override int GetHashCode()
		{
			return 0;
		}
	}
}
