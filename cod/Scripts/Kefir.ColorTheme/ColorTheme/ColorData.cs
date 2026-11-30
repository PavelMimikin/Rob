using System;
using UnityEngine;

namespace ColorTheme
{
	[Serializable]
	public class ColorData
	{
		[SerializeField]
		public string Guid;

		[SerializeField]
		public string Name;

		[SerializeField]
		public Color Color;
	}
}
