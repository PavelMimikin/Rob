using ColorTheme;
using Game.Global.Inventory.Reveal.Views;
using UnityEngine;
using UnityEngine.UI;

namespace Game.Battle.Inventory.Reveal.Views
{
	[ExecuteAlways]
	public class InventoryItemIconRevealFxView : MonoBehaviour
	{
		private static readonly int _revealColorId;

		private static readonly int _glowColorId;

		private static readonly int _progressId;

		private static readonly int _glowIntensityId;

		private static readonly int _glowPowerId;

		[SerializeField]
		private Image _iconImage;

		private IconRevealFxSettings _settings;

		private Material _materialInstance;

		public void ApplySettings(IconRevealFxSettings settings, Material materialTemplate)
		{
		}

		public void SetProgress(float progress)
		{
		}

		public void EnableIconShine(Sprite sprite, PaletteColor color)
		{
		}

		public void DisableIconShine()
		{
		}

		private void OnDestroy()
		{
		}

		private void ApplyMaterialProperties()
		{
		}

		private void EnsureMaterialInstance(Material material)
		{
		}

		private void ReleaseMaterialInstance()
		{
		}
	}
}
