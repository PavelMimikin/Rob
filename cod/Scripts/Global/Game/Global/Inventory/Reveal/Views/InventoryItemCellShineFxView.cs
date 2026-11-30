using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.UI;

namespace Game.Global.Inventory.Reveal.Views
{
	[ExecuteAlways]
	public class InventoryItemCellShineFxView : MonoBehaviour
	{
		private static readonly int _shineColorId;

		private static readonly int _shineTextureId;

		private static readonly int _progressId;

		private static readonly int _angleId;

		private static readonly int _widthId;

		private static readonly int _softnessId;

		private static readonly int _intensityId;

		private static readonly int _rectId;

		private static readonly int _srcBlendId;

		private static readonly int _dstBlendId;

		private static readonly int _srcAlphaBlendId;

		private static readonly int _dstAlphaBlendId;

		[SerializeField]
		private Image _image;

		private RevealShineFxSettings _settings;

		private Material _materialInstance;

		private readonly Vector3[] _worldCorners;

		public void ApplySettings(RevealShineFxSettings settings, Material materialTemplate)
		{
		}

		public void EnableImage()
		{
		}

		public void DisableImage()
		{
		}

		public void SetProgress(float progress)
		{
		}

		private void OnDestroy()
		{
		}

		private void ApplyMaterialProperties()
		{
		}

		private void ApplyShineTexture()
		{
		}

		private void ApplyBlendMode()
		{
		}

		private void SetBlendMode(BlendMode srcBlend, BlendMode dstBlend, BlendMode srcAlphaBlend, BlendMode dstAlphaBlend)
		{
		}

		private void SetBlendModeProperty(int propertyId, BlendMode blendMode)
		{
		}

		private void ApplyRect()
		{
		}

		private Rect GetCanvasSpaceRect(RectTransform rectTransform)
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			return default(Rect);
		}

		private void SetMaterialDirty()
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
