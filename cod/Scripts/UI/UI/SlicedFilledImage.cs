using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.U2D;
using UnityEngine.UI;

namespace UI
{
	[RequireComponent(typeof(CanvasRenderer))]
	[AddComponentMenu("UI/Sliced Filled Image", 11)]
	public class SlicedFilledImage : MaskableGraphic, ISerializationCallbackReceiver, ILayoutElement, ICanvasRaycastFilter
	{
		public enum FillDirection
		{
			Right = 0,
			Left = 1,
			Up = 2,
			Down = 3
		}

		private static class SetPropertyUtility
		{
			public static bool SetStruct<T>(ref T currentValue, T newValue) where T : struct
			{
				return false;
			}

			public static bool SetClass<T>(ref T currentValue, T newValue) where T : class
			{
				return false;
			}
		}

		private static readonly Vector3[] _vertices;

		private static readonly Vector2[] _uvs;

		private static readonly Vector2[] _slicedVertices;

		private static readonly Vector2[] _slicedUVs;

		[SerializeField]
		private Sprite _sprite;

		[SerializeField]
		private FillDirection _fillDirection;

		[SerializeField]
		[Range(0f, 1f)]
		private float _fillAmount;

		[SerializeField]
		private bool _fillCenter;

		[SerializeField]
		private float _pixelsPerUnitMultiplier;

		[NonSerialized]
		private Sprite _overrideSprite;

		private bool _tracked;

		private static readonly List<SlicedFilledImage> _trackedTexturelessImages;

		private static bool _initialized;

		public Sprite sprite
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		public FillDirection fillDirection
		{
			get
			{
				return FillDirection.Right;
			}
			set
			{
			}
		}

		public float fillAmount
		{
			get
			{
				return 0f;
			}
			set
			{
			}
		}

		public bool fillCenter
		{
			get
			{
				return false;
			}
			set
			{
			}
		}

		public float pixelsPerUnitMultiplier
		{
			get
			{
				return 0f;
			}
			set
			{
			}
		}

		public float pixelsPerUnit
		{
			get
			{
				return 0f;
			}
		}

		public Sprite overrideSprite
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		private Sprite activeSprite
		{
			get
			{
				return null;
			}
		}

		public override Texture mainTexture
		{
			get
			{
				return null;
			}
		}

		public bool hasBorder
		{
			get
			{
				return false;
			}
		}

		public override Material material
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		public float alphaHitTestMinimumThreshold { get; set; }

		int ILayoutElement.layoutPriority
		{
			get
			{
				return 0;
			}
		}

		float ILayoutElement.minWidth
		{
			get
			{
				return 0f;
			}
		}

		float ILayoutElement.minHeight
		{
			get
			{
				return 0f;
			}
		}

		float ILayoutElement.flexibleWidth
		{
			get
			{
				return 0f;
			}
		}

		float ILayoutElement.flexibleHeight
		{
			get
			{
				return 0f;
			}
		}

		float ILayoutElement.preferredWidth
		{
			get
			{
				return 0f;
			}
		}

		float ILayoutElement.preferredHeight
		{
			get
			{
				return 0f;
			}
		}

		protected SlicedFilledImage()
		{
		}

		protected override void OnEnable()
		{
		}

		protected override void OnDisable()
		{
		}

		protected override void OnPopulateMesh(VertexHelper vh)
		{
		}

		protected override void UpdateMaterial()
		{
		}

		private void GenerateSlicedFilledSprite(VertexHelper vh)
		{
		}

		private Vector4 GetAdjustedBorders(Vector4 border, Rect adjustedRect)
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			return default(Vector4);
		}

		private void GenerateFilledSprite(VertexHelper vh, Vector4 vertices, Vector4 uvs, float fillAmount)
		{
		}

		void ILayoutElement.CalculateLayoutInputHorizontal()
		{
		}

		void ILayoutElement.CalculateLayoutInputVertical()
		{
		}

		bool ICanvasRaycastFilter.IsRaycastLocationValid(Vector2 screenPoint, Camera eventCamera)
		{
			return false;
		}

		void ISerializationCallbackReceiver.OnBeforeSerialize()
		{
		}

		void ISerializationCallbackReceiver.OnAfterDeserialize()
		{
		}

		private void TrackImage()
		{
		}

		private void UnTrackImage()
		{
		}

		private static void RebuildImage(SpriteAtlas spriteAtlas)
		{
		}
	}
}
