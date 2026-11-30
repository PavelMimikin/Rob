using ColorTheme;
using UnityEngine;

namespace Game.Battle
{
	[CreateAssetMenu(fileName = "AimTargetColorViewDescription", menuName = "ScriptableObjects/ColorStyles/AimTargetColorViewDescription")]
	public class AimTargetColorViewDescription : ScriptableObject
	{
		[SerializeField]
		private PaletteColor _neutralColor;

		[SerializeField]
		private PaletteColor _friendlyColor;

		[SerializeField]
		private PaletteColor _dangerousColor;

		public Color GetColor(AimTargetModel.DangerousLevel dangerousLevel)
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			return default(Color);
		}
	}
}
