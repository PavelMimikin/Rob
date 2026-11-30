using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using Tripolygon.UModeler.Models;
using Tripolygon.UModelerX.Models;
using UnityEngine;

namespace Tripolygon.UModelerX.Runtime
{
	[Serializable]
	[UMPropertyGroup]
	[UMStaticProperty(typeof(PaintBrushSettings), new string[] { "ProjectionType" })]
	public class TexturePaintLayer : INotifyPropertyChanged, ISerializationCallbackReceiver
	{
		public enum Type
		{
			Paint = 0,
			Fill = 1,
			Group = 2,
			Sticker = 3,
			Text = 4,
			Shape = 5
		}

		public enum ParametricShapeKind
		{
			Rectangle = 0,
			Ellipse = 1,
			Line = 2
		}

		private readonly PropertiesObject obj;

		public int id;

		public Type type;

		public BlendType blendtype;

		public string name;

		public int opacity;

		public bool visible;

		[SerializeField]
		private int group;

		[SerializeField]
		private TexturePaintData paintData;

		public List<TexturePaintProperty> TexturePaintProperty;

		public Vector2 tiling;

		public Vector2 offset;

		public float rotation;

		public Vector3 decalnormal;

		public Vector3 decalsize;

		public float decalrotation;

		public Vector3 decalposition;

		public Vector3 cameraposition;

		public Vector3 cameradirection;

		public bool iso;

		public float decalSizeAspectRatio;

		[SerializeField]
		private bool isMaskSelected;

		public Vector2[] wrapoffset;

		private readonly List<TexturePaintLayer> childList;

		public List<TexturePaintBitmap> bitmap;

		[CompilerGenerated]
		private readonly TexturePaintPropertyCollection _003CProperties_003Ek__BackingField;

		private TexturePaintLayer parent;

		private int insertionIndex;

		private float brightness;

		private float contrast;

		private float hue;

		private float saturation;

		private float lightness;

		private float blurRadius;

		private bool brightnessEnabled;

		private bool hueEnabled;

		private bool blurEnabled;

		[SerializeField]
		private TexturePaintTextPayload textPayload;

		[SerializeField]
		private TexturePaintShapePayload shapePayload;

		[SerializeField]
		private TexturePaintParametricTransformPayload parametricPayload;

		public bool IsParametricLayer
		{
			get
			{
				return false;
			}
		}

		public List<TexturePaintBitmap> Bitmaps
		{
			get
			{
				return null;
			}
		}

		public TexturePaintPropertyCollection Properties
		{
			[CompilerGenerated]
			get
			{
				return _003CProperties_003Ek__BackingField;
			}
		}

		public IList<TexturePaintLayer> Childs
		{
			get
			{
				return null;
			}
		}

		public string Name
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		public BlendType BlendType
		{
			get
			{
				return BlendType.Normal;
			}
			set
			{
			}
		}

		public bool IsVisible
		{
			get
			{
				return false;
			}
			set
			{
			}
		}

		public int Opacity
		{
			get
			{
				return 0;
			}
			set
			{
			}
		}

		[UMProperty(Category = "Fill")]
		[AffectsSceneView]
		[AffectsPainting2D]
		public Vector2 Tiling
		{
			get
			{
				//IL_0002: Unknown result type (might be due to invalid IL or missing references)
				//IL_0008: Unknown result type (might be due to invalid IL or missing references)
				return default(Vector2);
			}
			set
			{
			}
		}

		[UMProperty(Category = "Fill")]
		[AffectsSceneView]
		[AffectsPainting2D]
		public Vector2 Offset
		{
			get
			{
				//IL_0002: Unknown result type (might be due to invalid IL or missing references)
				//IL_0008: Unknown result type (might be due to invalid IL or missing references)
				return default(Vector2);
			}
			set
			{
			}
		}

		[UMProperty(Category = "Fill")]
		[ValidationRange(0f, 360f)]
		[AffectsSceneView]
		[AffectsPainting2D]
		public float Rotation
		{
			get
			{
				return 0f;
			}
			set
			{
			}
		}

		[UMProperty(DisplayName = "Width", Category = "Sticker", DefaultValue = -1.7E-44f)]
		[AffectsSceneView]
		[AffectsPainting2D]
		[ValidationRange(0.001f, 1000f)]
		[BaseEditor]
		public float StickerWidth
		{
			get
			{
				return 0f;
			}
			set
			{
			}
		}

		public ProjectionType ProjectionType
		{
			get
			{
				return ProjectionType.Surface;
			}
			set
			{
			}
		}

		[UMProperty(DisplayName = "Height", Category = "Sticker", DefaultValue = -1.7E-44f)]
		[AffectsSceneView]
		[AffectsPainting2D]
		[ValidationRange(0.001f, 1000f)]
		[BaseEditor]
		public float StickerHeight
		{
			get
			{
				return 0f;
			}
			set
			{
			}
		}

		[UMProperty(DisplayName = "Constrain Aspect Ratio", Category = "Sticker", DefaultValue = true)]
		public bool StickerSizeConstrainAspectRatio
		{
			get
			{
				return false;
			}
			set
			{
			}
		}

		[UMProperty(DisplayName = "Depth", Category = "Sticker")]
		[AffectsSceneView]
		[ValidationRange(0.01f, 1000f)]
		[BaseEditor]
		public float StickerDepth
		{
			get
			{
				return 0f;
			}
			set
			{
			}
		}

		[UMProperty(DisplayName = "Rotation", Category = "Sticker")]
		[AffectsSceneView]
		public float StickerRotation
		{
			get
			{
				return 0f;
			}
			set
			{
			}
		}

		[UMProperty(DisplayName = "Direction", Category = "Sticker")]
		[AffectsSceneView]
		public Vector3 StickerNormal
		{
			get
			{
				//IL_0002: Unknown result type (might be due to invalid IL or missing references)
				//IL_0008: Unknown result type (might be due to invalid IL or missing references)
				return default(Vector3);
			}
			set
			{
			}
		}

		[UMProperty(DisplayName = "Position", Category = "Sticker")]
		[AffectsSceneView]
		public Vector3 StickerPosition
		{
			get
			{
				//IL_0002: Unknown result type (might be due to invalid IL or missing references)
				//IL_0008: Unknown result type (might be due to invalid IL or missing references)
				return default(Vector3);
			}
			set
			{
			}
		}

		public int Group
		{
			get
			{
				return 0;
			}
			set
			{
			}
		}

		public bool HasMask
		{
			get
			{
				return false;
			}
		}

		public bool IsMaskSelected
		{
			get
			{
				return false;
			}
			set
			{
			}
		}

		public Vector2[] Wrapoffset
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		internal bool BrightnessEnabled
		{
			get
			{
				return false;
			}
			set
			{
			}
		}

		internal bool HueEnabled
		{
			get
			{
				return false;
			}
			set
			{
			}
		}

		internal bool BlurEnabled
		{
			get
			{
				return false;
			}
			set
			{
			}
		}

		internal float Brightness
		{
			get
			{
				return 0f;
			}
			set
			{
			}
		}

		internal float Contrast
		{
			get
			{
				return 0f;
			}
			set
			{
			}
		}

		internal float Hue
		{
			get
			{
				return 0f;
			}
			set
			{
			}
		}

		internal float Saturation
		{
			get
			{
				return 0f;
			}
			set
			{
			}
		}

		internal float Lightness
		{
			get
			{
				return 0f;
			}
			set
			{
			}
		}

		internal float BlurRadius
		{
			get
			{
				return 0f;
			}
			set
			{
			}
		}

		public TexturePaintLayer Parent
		{
			get
			{
				return null;
			}
			internal set
			{
			}
		}

		internal TexturePaintData PaintData
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		public string TextContent
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		public string TextFontIdentifier
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		public int TextFontSize
		{
			get
			{
				return 0;
			}
			set
			{
			}
		}

		public bool TextBold
		{
			get
			{
				return false;
			}
			set
			{
			}
		}

		public bool TextItalic
		{
			get
			{
				return false;
			}
			set
			{
			}
		}

		public TextAnchor TextAlignment
		{
			get
			{
				return (TextAnchor)0;
			}
			set
			{
			}
		}

		public Color TextColor
		{
			get
			{
				//IL_0002: Unknown result type (might be due to invalid IL or missing references)
				//IL_0008: Unknown result type (might be due to invalid IL or missing references)
				return default(Color);
			}
			set
			{
			}
		}

		public Vector4 TextBoxRect
		{
			get
			{
				//IL_0002: Unknown result type (might be due to invalid IL or missing references)
				//IL_0008: Unknown result type (might be due to invalid IL or missing references)
				return default(Vector4);
			}
			set
			{
			}
		}

		public ParametricShapeKind ShapeKind
		{
			get
			{
				return ParametricShapeKind.Rectangle;
			}
			set
			{
			}
		}

		public Vector2 ShapeAnchor
		{
			get
			{
				//IL_0002: Unknown result type (might be due to invalid IL or missing references)
				//IL_0008: Unknown result type (might be due to invalid IL or missing references)
				return default(Vector2);
			}
			set
			{
			}
		}

		public Vector2 ShapeCurrent
		{
			get
			{
				//IL_0002: Unknown result type (might be due to invalid IL or missing references)
				//IL_0008: Unknown result type (might be due to invalid IL or missing references)
				return default(Vector2);
			}
			set
			{
			}
		}

		public float ShapeStrokeWidth
		{
			get
			{
				return 0f;
			}
			set
			{
			}
		}

		public Color ShapeStrokeColor
		{
			get
			{
				//IL_0002: Unknown result type (might be due to invalid IL or missing references)
				//IL_0008: Unknown result type (might be due to invalid IL or missing references)
				return default(Color);
			}
			set
			{
			}
		}

		public Color ShapeFillColor
		{
			get
			{
				//IL_0002: Unknown result type (might be due to invalid IL or missing references)
				//IL_0008: Unknown result type (might be due to invalid IL or missing references)
				return default(Color);
			}
			set
			{
			}
		}

		public int ShapeStrokeStyle
		{
			get
			{
				return 0;
			}
			set
			{
			}
		}

		public float ShapeCornerRadius
		{
			get
			{
				return 0f;
			}
			set
			{
			}
		}

		public int ShapeLineCap
		{
			get
			{
				return 0;
			}
			set
			{
			}
		}

		public string ParametricChannel
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		public Matrix4x4 ParametricContentToWorld
		{
			get
			{
				//IL_0002: Unknown result type (might be due to invalid IL or missing references)
				//IL_0008: Unknown result type (might be due to invalid IL or missing references)
				return default(Matrix4x4);
			}
			set
			{
			}
		}

		public Vector2[] ParametricQuadCorners
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		public event PropertyChangedEventHandler PropertyChanged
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

		internal void InsertProperty(int index, TexturePaintChannel channel, TexturePaintProperty property)
		{
		}

		internal void InsertProperty(int index, TexturePaintChannel channel)
		{
		}

		internal void AddProperty(params TexturePaintChannel[] channels)
		{
		}

		internal void RemoveProperty(params TexturePaintChannel[] channels)
		{
		}

		public bool IsParentOf(TexturePaintLayer paintLayer)
		{
			return false;
		}

		public bool IsChildOf(TexturePaintLayer paintLayer)
		{
			return false;
		}

		public bool IsAncestorOf(TexturePaintLayer paintLayer)
		{
			return false;
		}

		public bool IsDescendantOf(TexturePaintLayer paintLayer)
		{
			return false;
		}

		public void SetParent(TexturePaintLayer parent, int insertionIndex)
		{
		}

		public void MoveChild(int oldIndex, int newIndex)
		{
		}

		[OnPropertyValidate("Parent")]
		protected virtual void OnParentValidate(TexturePaintLayer value)
		{
		}

		[OnPropertyChanging("Parent")]
		private void OnParentPropertyChanging()
		{
		}

		[OnPropertyChanged("Parent")]
		private void OnParentPropertyChanged()
		{
		}

		protected virtual void OnPropertyChanged(PropertyChangedEventArgs e)
		{
		}

		protected void InvokePropertyChangedEvent(string propertyName)
		{
		}

		private void PaintProperty_PropertyChanged(object sender, PropertyChangedEventArgs e)
		{
		}

		private TexturePaintProperty GetProperty(TexturePaintProperty property)
		{
			return null;
		}

		[OnPropertyChanged("StickerHeight")]
		private void OnStickerHeightPropertyChanged()
		{
		}

		[OnPropertyChanged("StickerWidth")]
		private void OnStickerWidthPropertyChanged()
		{
		}

		public RenderTexture GetBitmap(string channel)
		{
			return null;
		}

		void ISerializationCallbackReceiver.OnBeforeSerialize()
		{
		}

		void ISerializationCallbackReceiver.OnAfterDeserialize()
		{
		}

		private TexturePaintTextPayload EnsureTextPayload()
		{
			return null;
		}

		private TexturePaintShapePayload EnsureShapePayload()
		{
			return null;
		}

		private TexturePaintParametricTransformPayload EnsureParametricPayload()
		{
			return null;
		}
	}
}
