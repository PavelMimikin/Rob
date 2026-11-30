using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using Tripolygon.UModeler.Models;
using UnityEngine;

namespace Tripolygon.UModelerX.Runtime
{
	[Serializable]
	[UMPropertyGroup]
	public class TexturePaintProperty : INotifyPropertyChanged, ICloneable
	{
		private readonly PropertiesObject obj;

		public string channel;

		[SerializeField]
		private bool active;

		public Color color;

		public float value;

		public Texture filltexture;

		public static List<TexturePaintProperty> DefaultValue;

		public static List<TexturePaintProperty> WhiteValue;

		[CompilerGenerated]
		private static readonly IReadOnlyDictionary<string, TexturePaintProperty> _003CDefaultProperties_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly IReadOnlyDictionary<string, TexturePaintProperty> _003CWhiteProperties_003Ek__BackingField;

		private static List<TexturePaintProperty> brushValue;

		[CompilerGenerated]
		private static readonly IReadOnlyDictionary<string, TexturePaintProperty> _003CBrushProperties_003Ek__BackingField;

		public bool IsActive
		{
			get
			{
				return false;
			}
			set
			{
			}
		}

		[UMProperty(DisplayName = "Texture", Category = "Texture")]
		[AffectsSceneView]
		public Texture FillTexture
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		[UMProperty(Category = "ColorChannel")]
		[AffectsSceneView]
		public Color Color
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

		[UMProperty(Category = "AlphaChannel")]
		[ValidationRange(0f, 1f)]
		[ColorIntensityEditor]
		[AffectsSceneView]
		public float Value
		{
			get
			{
				return 0f;
			}
			set
			{
			}
		}

		public static IReadOnlyDictionary<string, TexturePaintProperty> DefaultProperties
		{
			[CompilerGenerated]
			get
			{
				return _003CDefaultProperties_003Ek__BackingField;
			}
		}

		public static IReadOnlyDictionary<string, TexturePaintProperty> WhiteProperties
		{
			[CompilerGenerated]
			get
			{
				return _003CWhiteProperties_003Ek__BackingField;
			}
		}

		public static List<TexturePaintProperty> BrushValue
		{
			get
			{
				return null;
			}
		}

		public static IReadOnlyDictionary<string, TexturePaintProperty> BrushProperties
		{
			[CompilerGenerated]
			get
			{
				return _003CBrushProperties_003Ek__BackingField;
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

		public TexturePaintProperty Clone()
		{
			return null;
		}

		internal void Deserialize(string channel, bool active, Color32 color, float value, Texture texture)
		{
		}

		public static TexturePaintProperty Find(IList<TexturePaintProperty> properties, string name, bool create)
		{
			return null;
		}

		public static void EnableChannel(string name)
		{
		}

		public static void SetChannel(IList<TexturePaintProperty> properties, string name, object value)
		{
		}

		public static void SetValue(IList<TexturePaintProperty> properties, string name, Color color)
		{
		}

		public static void SetValue(IList<TexturePaintProperty> properties, string name, Texture texture)
		{
		}

		public static void SetValue(IList<TexturePaintProperty> properties, string name, float value)
		{
		}

		public static void SetActive(IList<TexturePaintProperty> properties, string name, bool active)
		{
		}

		protected virtual void OnPropertyChanged(PropertyChangedEventArgs e)
		{
		}

		protected void InvokePropertyChangedEvent(string propertyName)
		{
		}

		object ICloneable.Clone()
		{
			return null;
		}
	}
}
