using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using Tripolygon.UModeler.Models;
using UnityEngine;

namespace Tripolygon.UModelerX.Runtime;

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

	private static List<TexturePaintProperty> brushValue;

	[CompilerGenerated]
	private PropertyChangedEventHandler m_PropertyChanged;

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
			return default;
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

	public static IReadOnlyDictionary<string, TexturePaintProperty> DefaultProperties { get; }

	public static IReadOnlyDictionary<string, TexturePaintProperty> WhiteProperties { get; }

	public static List<TexturePaintProperty> BrushValue => null;

	public static IReadOnlyDictionary<string, TexturePaintProperty> BrushProperties { get; }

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
