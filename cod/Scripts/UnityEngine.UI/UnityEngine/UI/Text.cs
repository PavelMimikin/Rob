using System;

namespace UnityEngine.UI
{
	[RequireComponent(typeof(CanvasRenderer))]
	[AddComponentMenu("UI (Canvas)/Legacy/Text", 100)]
	public class Text : MaskableGraphic, ILayoutElement
	{
		[SerializeField]
		private FontData m_FontData;

		[TextArea(3, 10)]
		[SerializeField]
		protected string m_Text;

		private TextGenerator m_TextCache;

		private TextGenerator m_TextCacheForLayout;

		protected static Material s_DefaultText;

		[NonSerialized]
		protected bool m_DisableFontTextureRebuiltCallback;

		private readonly UIVertex[] m_TempVerts;

		public TextGenerator cachedTextGenerator
		{
			get
			{
				return null;
			}
		}

		public TextGenerator cachedTextGeneratorForLayout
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

		public Font font
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		public virtual string text
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		public bool supportRichText
		{
			get
			{
				return false;
			}
			set
			{
			}
		}

		public bool resizeTextForBestFit
		{
			get
			{
				return false;
			}
			set
			{
			}
		}

		public int resizeTextMinSize
		{
			get
			{
				return 0;
			}
			set
			{
			}
		}

		public int resizeTextMaxSize
		{
			get
			{
				return 0;
			}
			set
			{
			}
		}

		public TextAnchor alignment
		{
			get
			{
				return (TextAnchor)0;
			}
			set
			{
			}
		}

		public bool alignByGeometry
		{
			get
			{
				return false;
			}
			set
			{
			}
		}

		public int fontSize
		{
			get
			{
				return 0;
			}
			set
			{
			}
		}

		public HorizontalWrapMode horizontalOverflow
		{
			get
			{
				return (HorizontalWrapMode)0;
			}
			set
			{
			}
		}

		public VerticalWrapMode verticalOverflow
		{
			get
			{
				return (VerticalWrapMode)0;
			}
			set
			{
			}
		}

		public float lineSpacing
		{
			get
			{
				return 0f;
			}
			set
			{
			}
		}

		public FontStyle fontStyle
		{
			get
			{
				return (FontStyle)0;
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

		public virtual float minWidth
		{
			get
			{
				return 0f;
			}
		}

		public virtual float preferredWidth
		{
			get
			{
				return 0f;
			}
		}

		public virtual float flexibleWidth
		{
			get
			{
				return 0f;
			}
		}

		public virtual float minHeight
		{
			get
			{
				return 0f;
			}
		}

		public virtual float preferredHeight
		{
			get
			{
				return 0f;
			}
		}

		public virtual float flexibleHeight
		{
			get
			{
				return 0f;
			}
		}

		public virtual int layoutPriority
		{
			get
			{
				return 0;
			}
		}

		protected Text()
		{
		}

		public void FontTextureChanged()
		{
		}

		protected override void OnEnable()
		{
		}

		protected override void OnDisable()
		{
		}

		protected override void UpdateGeometry()
		{
		}

		internal void AssignDefaultFont()
		{
		}

		internal void AssignDefaultFontIfNecessary()
		{
		}

		public TextGenerationSettings GetGenerationSettings(Vector2 extents)
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			return default(TextGenerationSettings);
		}

		public static Vector2 GetTextAnchorPivot(TextAnchor anchor)
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			return default(Vector2);
		}

		protected override void OnPopulateMesh(VertexHelper toFill)
		{
		}

		public virtual void CalculateLayoutInputHorizontal()
		{
		}

		public virtual void CalculateLayoutInputVertical()
		{
		}
	}
}
