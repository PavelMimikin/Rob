using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using Tripolygon.UModeler.Models;
using UnityEngine;

namespace Tripolygon.UModelerX.Runtime
{
	[UMPropertyGroup]
	[UMSettings]
	public static class PaintBrushSettings
	{
		private static readonly PropertiesObject obj;

		private static bool brushScreenSpace;

		private static bool enableOpacity;

		private static float minOpacity;

		private static float maxOpacity;

		private static bool enableBrushSize;

		private static float minBrushSize;

		private static float maxBrushSize;

		private static int size;

		private static float worldSize;

		private static bool fillCameraBased;

		private static bool eraseMode;

		private static bool triangleMode;

		private static bool sd_projectiononly;

		private static string sd_address;

		private static string sd_prompt;

		private static string sd_negative_prompt;

		private static long sd_seed;

		private static float sd_cfgscale;

		private static string sd_sampler;

		private static string sd_model;

		private static int sd_samplingstep;

		private static int sd_batchcount;

		private static int sd_imagesize;

		private static bool sd_tiling;

		private static bool sd_restoreface;

		private static bool sd_usedepth;

		private static bool sd_repeat_generation;

		private static float sd_depthnear;

		private static float sd_depthfar;

		private static float sd_controlweight0;

		private static string sd_controlmode0;

		private static bool sd_img2img;

		private static bool sd_custominput;

		private static Texture2D sd_customtexture;

		private static bool sd_inpaint;

		private static string sd_controlnet1;

		private static string sd_controlmodel1;

		private static string sd_controlinput1;

		private static float sd_controlweight1;

		private static string sd_controlmode1;

		private static float sd_controlstylefidelity1;

		private static int sd_controlcannylowthreshold1;

		private static int sd_controlcannyhighthreshold1;

		private static Texture2D sd_controlinputtex1;

		private static string sd_controlnet2;

		private static string sd_controlmodel2;

		private static string sd_controlinput2;

		private static float sd_controlweight2;

		private static string sd_controlmode2;

		private static float sd_controlstylefidelity2;

		private static int sd_controlcannylowthreshold2;

		private static int sd_controlcannyhighthreshold2;

		private static Texture2D sd_controlinputtex2;

		private static string sd_maskedcontent;

		private static string sd_controlnet_model;

		private static float sd_denoising;

		private static string sd_prompt_history;

		private static string sd_recent_export_path;

		private static bool sd_hires;

		private static string sd_upscaler;

		private static float sd_upscaler_denoise_strength;

		private static float sd_upscale;

		private static int sd_hires_steps;

		private static int opacity;

		private static int hardness;

		private static int jittering;

		private static float spacing;

		private static float maskValue;

		private static float brushRotation;

		private static BrushShape brushShape;

		private static ProjectionType projectionType;

		private static float penPressure;

		private static bool penConnected;

		private static bool isUsingPen;

		public static List<string> Samplers;

		public static List<string> Models;

		public static List<string> ControlnetModelList;

		public static List<string> ControlnetModulelList;

		public static List<string> UpscalerList;

		[UMProperty(/*Could not decode attribute arguments.*/)]
		public static bool BrushScreenSpace
		{
			get
			{
				return false;
			}
			set
			{
			}
		}

		[UMProperty(/*Could not decode attribute arguments.*/)]
		[ImageToggleEditor]
		public static bool EnableOpacity
		{
			get
			{
				return false;
			}
			set
			{
			}
		}

		[UMProperty(/*Could not decode attribute arguments.*/)]
		[ValidationRange(0.01f, 1f)]
		public static float MinOpacity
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
		[ValidationRange(0.01f, 1f)]
		public static float MaxOpacity
		{
			get
			{
				return 0f;
			}
			set
			{
			}
		}

		public static float ActualOpacity
		{
			get
			{
				return 0f;
			}
		}

		[UMProperty(/*Could not decode attribute arguments.*/)]
		[ImageToggleEditor]
		public static bool EnableBrushSize
		{
			get
			{
				return false;
			}
			set
			{
			}
		}

		[UMProperty(/*Could not decode attribute arguments.*/)]
		[ValidationRange(0.01f, 1f)]
		public static float MinBrushSize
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
		[ValidationRange(0.01f, 1f)]
		public static float MaxBrushSize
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
		[ValidationRange(10f, 500f)]
		public static int Size
		{
			get
			{
				return 0;
			}
			set
			{
			}
		}

		[UMProperty(/*Could not decode attribute arguments.*/)]
		[ValidationRange(0f, 1f)]
		public static float WorldSize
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
		[ValidationRange(0f, 100f)]
		public static int Opacity
		{
			get
			{
				return 0;
			}
			set
			{
			}
		}

		[UMProperty(DisplayName = "Hardness", Category = "BrushPaint")]
		[ValidationRange(0f, 100f)]
		public static int Hardness
		{
			get
			{
				return 0;
			}
			set
			{
			}
		}

		[UMProperty(/*Could not decode attribute arguments.*/)]
		[ValidationRange(0.1f, 10f)]
		public static float Spacing
		{
			get
			{
				return 0f;
			}
			set
			{
			}
		}

		[UMProperty(DisplayName = "Jittering", Category = "BrushPaint")]
		[ValidationRange(0f, 100f)]
		public static int Jittering
		{
			get
			{
				return 0;
			}
			set
			{
			}
		}

		[UMProperty(DefaultValue = true)]
		[Browsable(false)]
		public static bool PenConnected
		{
			get
			{
				return false;
			}
			set
			{
			}
		}

		public static bool IsUsingPen
		{
			get
			{
				return false;
			}
			set
			{
			}
		}

		public static float PenPressure
		{
			get
			{
				return 0f;
			}
			set
			{
			}
		}

		[UMProperty]
		public static float BrushRotation
		{
			get
			{
				return 0f;
			}
			set
			{
			}
		}

		[UMProperty(Category = "BrushPaint")]
		public static BrushShape BrushShape
		{
			get
			{
				return BrushShape.Sphere;
			}
			set
			{
			}
		}

		[UMProperty(Category = "Sticker")]
		public static ProjectionType ProjectionType
		{
			get
			{
				return ProjectionType.Surface;
			}
			set
			{
			}
		}

		[UMProperty(/*Could not decode attribute arguments.*/)]
		[ValidationRange(0f, 1f)]
		[ColorIntensityEditor]
		public static float MaskValue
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
		public static bool FillCameraBased
		{
			get
			{
				return false;
			}
			set
			{
			}
		}

		[UMProperty(/*Could not decode attribute arguments.*/)]
		public static bool EraseMode
		{
			get
			{
				return false;
			}
			set
			{
			}
		}

		[UMProperty(/*Could not decode attribute arguments.*/)]
		public static bool TriangleMode
		{
			get
			{
				return false;
			}
			set
			{
			}
		}

		[UMProperty(/*Could not decode attribute arguments.*/)]
		public static bool ProjectionOnly
		{
			get
			{
				return false;
			}
			set
			{
			}
		}

		[UMProperty(/*Could not decode attribute arguments.*/)]
		public static string Address
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		[UMProperty(/*Could not decode attribute arguments.*/)]
		public static string PromptHistory
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		[UMProperty(/*Could not decode attribute arguments.*/)]
		[UMMetadata("LineCount", 3)]
		public static string Prompt
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		[UMProperty(/*Could not decode attribute arguments.*/)]
		[UMMetadata("LineCount", 3)]
		public static string NegativePrompt
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		[UMProperty(/*Could not decode attribute arguments.*/)]
		public static long Seed
		{
			get
			{
				return 0L;
			}
			set
			{
			}
		}

		[UMProperty(/*Could not decode attribute arguments.*/)]
		[ValidationRange(1f, 30f)]
		public static float CFGScale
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
		[GenAIModelValidationSet]
		[UMPropertyEditor("Tripolygon.UModeler.Editor.UI.Controls.PropertyEditors.UnityEditors.ObjectEditor, Tripolygon.UModelerX.Editor, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null")]
		public static string SDModel
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		[UMProperty(/*Could not decode attribute arguments.*/)]
		[GenAISamplerValidationSet]
		[UMPropertyEditor("Tripolygon.UModeler.Editor.UI.Controls.PropertyEditors.UnityEditors.ObjectEditor, Tripolygon.UModelerX.Editor, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null")]
		public static string Sampler
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		[UMProperty(/*Could not decode attribute arguments.*/)]
		[ValidationRange(1f, 150f)]
		public static int SamplingStep
		{
			get
			{
				return 0;
			}
			set
			{
			}
		}

		[UMProperty(/*Could not decode attribute arguments.*/)]
		[ValidationSet(new object[] { 1, 2, 3, 4 })]
		public static int BatchCount
		{
			get
			{
				return 0;
			}
			set
			{
			}
		}

		[UMProperty(/*Could not decode attribute arguments.*/)]
		[ValidationRange(64f, 2048f)]
		public static int ImageSize
		{
			get
			{
				return 0;
			}
			set
			{
			}
		}

		[UMProperty(/*Could not decode attribute arguments.*/)]
		public static bool Tiling
		{
			get
			{
				return false;
			}
			set
			{
			}
		}

		[UMProperty(/*Could not decode attribute arguments.*/)]
		public static bool RestoreFaces
		{
			get
			{
				return false;
			}
			set
			{
			}
		}

		[UMProperty(/*Could not decode attribute arguments.*/)]
		public static bool DepthMap
		{
			get
			{
				return false;
			}
			set
			{
			}
		}

		[UMProperty(/*Could not decode attribute arguments.*/)]
		public static bool MakeDepthMap
		{
			get
			{
				return false;
			}
			set
			{
			}
		}

		[UMProperty(/*Could not decode attribute arguments.*/)]
		public static bool RepeatGeneration
		{
			get
			{
				return false;
			}
			set
			{
			}
		}

		[UMProperty(/*Could not decode attribute arguments.*/)]
		[GenAIControlnetModelValidationSet]
		[UMPropertyEditor("Tripolygon.UModeler.Editor.UI.Controls.PropertyEditors.UnityEditors.ObjectEditor, Tripolygon.UModelerX.Editor, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null")]
		public static string ControlnetModel
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		[UMProperty(/*Could not decode attribute arguments.*/)]
		[ValidationRange(0f, 2f)]
		public static float ExtraControlnetWeight0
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
		[ValidationSet(new object[] { "Balanced", "My prompt is more important", "ControlnNet is more important" })]
		public static string ExtraControlnetMode0
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		[UMProperty(/*Could not decode attribute arguments.*/)]
		public static float DepthNearPlane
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
		public static float DepthFarPlane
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
		public static bool Img2Img
		{
			get
			{
				return false;
			}
			set
			{
			}
		}

		[UMProperty(/*Could not decode attribute arguments.*/)]
		public static bool CustomInput
		{
			get
			{
				return false;
			}
			set
			{
			}
		}

		[UMProperty(DisplayName = "    Custom Texture", Category = "Img2ImgCustomTexture")]
		public static Texture2D CustomTexture
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		[UMProperty(/*Could not decode attribute arguments.*/)]
		[ValidationRange(0f, 1f)]
		public static float Denoising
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
		[ValidationSet(new object[] { "none", "Fill", "Original", "LatentNoise", "LatentNothing" })]
		public static string InpaintMaskedContent
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		[UMProperty(/*Could not decode attribute arguments.*/)]
		[GenAIControlnetModuleValidationSet]
		[UMPropertyEditor("Tripolygon.UModeler.Editor.UI.Controls.PropertyEditors.UnityEditors.ObjectEditor, Tripolygon.UModelerX.Editor, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null")]
		public static string UseExtraControlnet1
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		[UMProperty(/*Could not decode attribute arguments.*/)]
		[GenAIControlnetModelValidationSet]
		[UMPropertyEditor("Tripolygon.UModeler.Editor.UI.Controls.PropertyEditors.UnityEditors.ObjectEditor, Tripolygon.UModelerX.Editor, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null")]
		public static string ExtraControlnetModel1
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		[UMProperty(/*Could not decode attribute arguments.*/)]
		[ValidationRange(0f, 2f)]
		public static float ExtraControlnetWeight1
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
		[ValidationRange(0f, 1f)]
		public static float ExtraControlnetStyleFidelity1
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
		[ValidationRange(1f, 255f)]
		public static int ExtraControlnetCannyLowThreshold1
		{
			get
			{
				return 0;
			}
			set
			{
			}
		}

		[UMProperty(/*Could not decode attribute arguments.*/)]
		[ValidationRange(1f, 255f)]
		public static int ExtraControlnetCannyHighThreshold1
		{
			get
			{
				return 0;
			}
			set
			{
			}
		}

		[UMProperty(/*Could not decode attribute arguments.*/)]
		[ValidationSet(new object[] { "Balanced", "My prompt is more important", "ControlnNet is more important" })]
		public static string ExtraControlnetMode1
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		[UMProperty(/*Could not decode attribute arguments.*/)]
		[ValidationSet(new object[] { "SceneMap", "SceneMap_NoAlbedo", "DepthMap", "CustomTexture" })]
		public static string ExtraControlnetInput1
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		[UMProperty(DisplayName = "  Custom Texture", Category = "UseExtraControlnetCustomTexture1")]
		public static Texture2D ExtraControlnetTex1
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		[UMProperty(/*Could not decode attribute arguments.*/)]
		[GenAIControlnetModuleValidationSet]
		[UMPropertyEditor("Tripolygon.UModeler.Editor.UI.Controls.PropertyEditors.UnityEditors.ObjectEditor, Tripolygon.UModelerX.Editor, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null")]
		public static string UseExtraControlnet2
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		[UMProperty(/*Could not decode attribute arguments.*/)]
		[GenAIControlnetModelValidationSet]
		[UMPropertyEditor("Tripolygon.UModeler.Editor.UI.Controls.PropertyEditors.UnityEditors.ObjectEditor, Tripolygon.UModelerX.Editor, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null")]
		public static string ExtraControlnetModel2
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		[UMProperty(/*Could not decode attribute arguments.*/)]
		[ValidationRange(0f, 2f)]
		public static float ExtraControlnetWeight2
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
		[ValidationRange(0f, 1f)]
		public static float ExtraControlnetStyleFidelity2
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
		[ValidationRange(1f, 255f)]
		public static int ExtraControlnetCannyLowThreshold2
		{
			get
			{
				return 0;
			}
			set
			{
			}
		}

		[UMProperty(/*Could not decode attribute arguments.*/)]
		[ValidationRange(1f, 255f)]
		public static int ExtraControlnetCannyHighThreshold2
		{
			get
			{
				return 0;
			}
			set
			{
			}
		}

		[UMProperty(/*Could not decode attribute arguments.*/)]
		[ValidationSet(new object[] { "Balanced", "My prompt is more important", "ControlnNet is more important" })]
		public static string ExtraControlnetMode2
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		[UMProperty(/*Could not decode attribute arguments.*/)]
		[ValidationSet(new object[] { "SceneMap", "SceneMap_NoAlbedo", "DepthMap", "CustomTexture" })]
		public static string ExtraControlnetInput2
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		[UMProperty(DisplayName = "  Custom Texture", Category = "UseExtraControlnetCustomTexture2")]
		public static Texture2D ExtraControlnetTex2
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		[UMProperty(/*Could not decode attribute arguments.*/)]
		public static bool HiresFix
		{
			get
			{
				return false;
			}
			set
			{
			}
		}

		[UMProperty(/*Could not decode attribute arguments.*/)]
		[GenAIUpscalerValidationSet]
		[UMPropertyEditor("Tripolygon.UModeler.Editor.UI.Controls.PropertyEditors.UnityEditors.ObjectEditor, Tripolygon.UModelerX.Editor, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null")]
		public static string Upscaler
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		[UMProperty(/*Could not decode attribute arguments.*/)]
		[ValidationRange(1f, 5f)]
		public static float UpscaleBy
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
		[ValidationRange(0f, 1f)]
		public static float UpscalerDenoisingStrength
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
		[ValidationRange(0f, 150f)]
		public static int HiresSteps
		{
			get
			{
				return 0;
			}
			set
			{
			}
		}

		[UMProperty(/*Could not decode attribute arguments.*/)]
		public static string RecentExportPath
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		public static string SelectedChannel { get; set; }

		public static string LayerFilter { get; set; }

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

		static PaintBrushSettings()
		{
		}

		public static bool IsModelFree(string controlnet)
		{
			return false;
		}

		private static void InvokePropertyChangedEvent(string propertyName)
		{
		}
	}
}
