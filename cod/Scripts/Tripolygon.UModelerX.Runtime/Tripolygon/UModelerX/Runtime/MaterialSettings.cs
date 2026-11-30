using System.ComponentModel;
using System.Runtime.CompilerServices;
using Tripolygon.UModeler.Models;
using UnityEngine;

namespace Tripolygon.UModelerX.Runtime
{
	[UMPropertyGroup("UModelerX", Category = "Material")]
	[UMSettings]
	[Priority(50)]
	public static class MaterialSettings
	{
		public enum UnityRenderpipeMode
		{
			BuiltIn = 0,
			URP = 1,
			HDRP = 2
		}

		private static readonly PropertiesObject obj;

		private static Texture2D materialTexture;

		private static float materialSmoothness;

		private static Vector2 materialTiling;

		private static Color materialColor;

		private static Material defaultMaterial;

		[UMProperty(DescriptorTypeName = "Tripolygon.UModelerX.Editor.Models.UMPropertyDescriptorDefaultMaterial, Tripolygon.UModelerX.Editor, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null")]
		[UMPropertyEditor("Tripolygon.UModelerX.Editor.Models.UMPropertyEditorDefaultMaterial, Tripolygon.UModelerX.Editor, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null")]
		public static Material DefaultMaterial
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		[UMProperty(DisplayName = "Texture", Category = "Material", DefaultValue = " Materials/UMo")]
		[AffectsSceneView]
		public static Texture2D MaterialTexture
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		[UMProperty(DisplayName = "Smoothness", Category = "Material", DefaultValue = -5.8486404E+35f)]
		[ValidationRange(0f, 1f)]
		[AffectsSceneView]
		public static float MaterialSmoothness
		{
			get
			{
				return 0f;
			}
			set
			{
			}
		}

		[UMProperty(/*Could not decode attribute arguments.*/)]
		[AffectsSceneView]
		public static Vector2 MaterialTiling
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

		[UMProperty(/*Could not decode attribute arguments.*/)]
		[AffectsSceneView]
		public static Color MaterialColor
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

		public static event PropertyChangedEventHandler PropertyChanged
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

		static MaterialSettings()
		{
		}

		private static bool IsChangableMaterial(Material material)
		{
			return false;
		}

		[OnPropertyChanged("MaterialTexture", SupressWarning = true)]
		[OnPropertyChanged("DefaultMaterial", SupressWarning = true)]
		private static void OnMaterialTextureChanged()
		{
		}

		[OnPropertyChanged("MaterialSmoothness", SupressWarning = true)]
		[OnPropertyChanged("DefaultMaterial", SupressWarning = true)]
		private static void OnMaterialSmoothness()
		{
		}

		[OnPropertyChanged("MaterialTiling", SupressWarning = true)]
		[OnPropertyChanged("DefaultMaterial", SupressWarning = true)]
		private static void OnMaterialTilingChanged()
		{
		}

		[OnPropertyChanged("MaterialColor", SupressWarning = true)]
		[OnPropertyChanged("DefaultMaterial", SupressWarning = true)]
		private static void OnMaterialColorChanged()
		{
		}

		private static void InvokePropertyChangedEvent(string propertyName)
		{
		}

		public static UnityRenderpipeMode GetRenderpipeMode()
		{
			return UnityRenderpipeMode.BuiltIn;
		}
	}
}
