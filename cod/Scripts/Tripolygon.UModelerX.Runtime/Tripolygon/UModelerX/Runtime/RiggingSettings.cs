using System.ComponentModel;
using System.Runtime.CompilerServices;
using Tripolygon.UModeler.Models;
using UnityEngine;

namespace Tripolygon.UModelerX.Runtime
{
	[UMPropertyGroup("UModelerX", Category = "Rigging")]
	[UMSettings]
	[Priority(30)]
	public static class RiggingSettings
	{
		private static readonly PropertiesObject obj;

		private static Color riggingBoneColor;

		private static Color riggingSelectedBoneColor;

		private static Color riggingWeightLowColor;

		private static Color riggingWeightHighColor;

		private static Color riggingWeightBrushColor;

		private static bool riggingWeightRGBColor;

		[UMProperty(/*Could not decode attribute arguments.*/)]
		[AffectsSceneView]
		public static Color RiggingBoneColor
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

		[UMProperty(/*Could not decode attribute arguments.*/)]
		[AffectsSceneView]
		public static Color RiggingSelectedBoneColor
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

		[UMProperty(/*Could not decode attribute arguments.*/)]
		[AffectsSceneView]
		public static Color RiggingWeightLowColor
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

		[UMProperty(/*Could not decode attribute arguments.*/)]
		[AffectsSceneView]
		public static Color RiggingWeightHighColor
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

		[UMProperty(/*Could not decode attribute arguments.*/)]
		[AffectsSceneView]
		public static Color RiggingWeightBrushColor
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

		[UMProperty(/*Could not decode attribute arguments.*/)]
		[AffectsSceneView]
		public static bool RiggingWeightRGBColor
		{
			get
			{
				return false;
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

		static RiggingSettings()
		{
		}

		private static void InvokePropertyChangedEvent(string propertyName)
		{
		}
	}
}
