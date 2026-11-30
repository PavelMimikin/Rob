using System.Runtime.CompilerServices;
using Framework.Replication.Enum;
using Framework.Replication.EnumItem;
using UnityEngine.Rendering.Universal;

namespace Game.Global.Settings
{
	public class AntialiasingDescription : EnumItem
	{
		private static readonly Enum<AntialiasingDescription> _enum;

		[CompilerGenerated]
		private readonly AntialiasingMode _003CAntialiasingMode_003Ek__BackingField;

		[CompilerGenerated]
		private readonly MsaaQuality _003CMsaaQuality_003Ek__BackingField;

		[CompilerGenerated]
		private readonly bool _003CHasDisplayName_003Ek__BackingField;

		[CompilerGenerated]
		private readonly string _003CDisplayName_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly AntialiasingDescription _003CDisabled_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly AntialiasingDescription _003CSmaa_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly AntialiasingDescription _003CX4_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly AntialiasingDescription _003CSmaaX4_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly AntialiasingDescription _003CTaa_003Ek__BackingField;

		public static ReadOnlyEnum<AntialiasingDescription> Enum
		{
			get
			{
				return null;
			}
		}

		public AntialiasingMode AntialiasingMode
		{
			[CompilerGenerated]
			get
			{
				return _003CAntialiasingMode_003Ek__BackingField;
			}
		}

		public MsaaQuality MsaaQuality
		{
			[CompilerGenerated]
			get
			{
				return _003CMsaaQuality_003Ek__BackingField;
			}
		}

		public bool HasDisplayName
		{
			[CompilerGenerated]
			get
			{
				return _003CHasDisplayName_003Ek__BackingField;
			}
		}

		public string DisplayName
		{
			[CompilerGenerated]
			get
			{
				return _003CDisplayName_003Ek__BackingField;
			}
		}

		public static AntialiasingDescription Disabled
		{
			[CompilerGenerated]
			get
			{
				return _003CDisabled_003Ek__BackingField;
			}
		}

		public static AntialiasingDescription Smaa
		{
			[CompilerGenerated]
			get
			{
				return _003CSmaa_003Ek__BackingField;
			}
		}

		public static AntialiasingDescription X4
		{
			[CompilerGenerated]
			get
			{
				return _003CX4_003Ek__BackingField;
			}
		}

		public static AntialiasingDescription SmaaX4
		{
			[CompilerGenerated]
			get
			{
				return _003CSmaaX4_003Ek__BackingField;
			}
		}

		public static AntialiasingDescription Taa
		{
			[CompilerGenerated]
			get
			{
				return _003CTaa_003Ek__BackingField;
			}
		}

		private AntialiasingDescription(string id, AntialiasingMode antialiasingMode, MsaaQuality msaaQuality, bool hasDisplayName)
			: base(null, 0)
		{
		}

		private static string BuildName(AntialiasingMode antialiasingMode, MsaaQuality msaaQuality)
		{
			return null;
		}

		private static string GetAntialiasingModeName(AntialiasingMode antialiasingMode)
		{
			return null;
		}

		private static string GetMsaaQualityName(MsaaQuality msaaQuality)
		{
			return null;
		}
	}
}
