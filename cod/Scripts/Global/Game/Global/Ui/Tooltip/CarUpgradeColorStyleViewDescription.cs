using ColorTheme;
using UnityEngine;

namespace Game.Global.UI.Tooltip
{
	[CreateAssetMenu(fileName = "CarUpgradeColorStyleViewDescription", menuName = "ScriptableObjects/ColorStyles/CarUpgradeColorStyleViewDescription")]
	public class CarUpgradeColorStyleViewDescription : ScriptableObject
	{
		[SerializeField]
		public PaletteColor _commonColor;

		[SerializeField]
		public PaletteColor _rareColor;

		public Color GetColorByRarityIndex(int rarity)
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			return default(Color);
		}
	}
}
