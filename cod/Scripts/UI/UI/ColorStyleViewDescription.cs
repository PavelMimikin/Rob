using ColorTheme;
using UnityEngine;

namespace UI
{
	[CreateAssetMenu(fileName = "ColorStyleViewDescription", menuName = "ScriptableObjects/ColorStyles/ColorStyle")]
	public class ColorStyleViewDescription : ScriptableObject
	{
		[field: SerializeField]
		public PaletteColor Primary { get; private set; }

		[field: SerializeField]
		public PaletteColor Secondary { get; private set; }
	}
}
