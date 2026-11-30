using System.ComponentModel;
using System.Runtime.CompilerServices;
using Tripolygon.UModeler.Models;

namespace Tripolygon.UModelerX.Runtime
{
	[UMPropertyGroup("UModelerX", Category = "Lightmap")]
	[UMSettings]
	[Priority(40)]
	public static class LightmapSettings
	{
		private static readonly PropertiesObject obj;

		private static bool autoGenerateLightmapUV;

		private static float angleError;

		private static float areaError;

		private static float hardAngle;

		private static float packMargin;

		[UMProperty(DefaultValue = true)]
		public static bool AutoGenerateLightmapUV
		{
			get
			{
				return false;
			}
			set
			{
			}
		}

		[UMProperty(DisplayName = "UnwrapParam Angle Error", DefaultValue = -2.3314602E-17f)]
		[ValidationRange(0f, 1f)]
		public static float AngleError
		{
			get
			{
				return 0f;
			}
			set
			{
			}
		}

		[UMProperty(DisplayName = "UnwrapParam Area Error", DefaultValue = 1.5882048E-23f)]
		[ValidationRange(0f, 1f)]
		public static float AreaError
		{
			get
			{
				return 0f;
			}
			set
			{
			}
		}

		[UMProperty(DisplayName = "UnwrapParam Hard Angle Error", DefaultValue = -4.6566195E-10f)]
		[ValidationRange(0f, 180f)]
		public static float HardAngle
		{
			get
			{
				return 0f;
			}
			set
			{
			}
		}

		[UMProperty(DisplayName = "UnwrapParam Pack Margin Error", DefaultValue = -1.7E-44f)]
		[ValidationRange(0f, 64f)]
		public static float PackMargin
		{
			get
			{
				return 0f;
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

		static LightmapSettings()
		{
		}

		private static void InvokePropertyChangedEvent(string propertyName)
		{
		}
	}
}
