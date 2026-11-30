using System.Runtime.CompilerServices;
using Framework.Replication.Enum;
using Framework.Replication.EnumItem;

namespace Game.Global.Settings
{
	public class RenderersCullingPresetDescription : EnumItem
	{
		private static readonly Enum<RenderersCullingPresetDescription> _enum;

		[CompilerGenerated]
		private static readonly RenderersCullingPresetDescription _003CLow_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly RenderersCullingPresetDescription _003CMedium_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly RenderersCullingPresetDescription _003CHigh_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly RenderersCullingPresetDescription _003CMaximum_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly RenderersCullingPresetDescription _003CRenderAll_003Ek__BackingField;

		public static ReadOnlyEnum<RenderersCullingPresetDescription> Enum
		{
			get
			{
				return null;
			}
		}

		public static RenderersCullingPresetDescription Low
		{
			[CompilerGenerated]
			get
			{
				return _003CLow_003Ek__BackingField;
			}
		}

		public static RenderersCullingPresetDescription Medium
		{
			[CompilerGenerated]
			get
			{
				return _003CMedium_003Ek__BackingField;
			}
		}

		public static RenderersCullingPresetDescription High
		{
			[CompilerGenerated]
			get
			{
				return _003CHigh_003Ek__BackingField;
			}
		}

		public static RenderersCullingPresetDescription Maximum
		{
			[CompilerGenerated]
			get
			{
				return _003CMaximum_003Ek__BackingField;
			}
		}

		public static RenderersCullingPresetDescription RenderAll
		{
			[CompilerGenerated]
			get
			{
				return _003CRenderAll_003Ek__BackingField;
			}
		}

		private RenderersCullingPresetDescription(string id)
			: base(null, 0)
		{
		}
	}
}
