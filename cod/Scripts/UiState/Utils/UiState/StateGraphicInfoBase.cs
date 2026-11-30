using ColorTheme;
using UnityEngine;
using UnityEngine.UI;

namespace Utils.UiState
{
	public abstract class StateGraphicInfoBase<TGraphic> : StateBehaviourInfoBase<TGraphic> where TGraphic : Graphic
	{
		[SerializeField]
		private Material _material;

		[SerializeField]
		private PaletteColor _paletteColor;

		[SerializeField]
		private bool _raycastTarget;

		public Material Material
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		public PaletteColor PaletteColor
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		public bool RaycastTarget
		{
			get
			{
				return false;
			}
			set
			{
			}
		}

		public override void Apply(TGraphic target)
		{
		}

		public override void Take(TGraphic target)
		{
		}
	}
}
