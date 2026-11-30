using System;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using Tripolygon.UModeler.Models;
using UnityEngine;

namespace Tripolygon.UModelerX.Runtime
{
	[Serializable]
	[UMPropertyGroup]
	public class TexturePaintChannel : INotifyPropertyChanged
	{
		public enum PixelFormat
		{
			RGB24 = 0,
			RGBA32 = 1,
			R8 = 2
		}

		private readonly PropertiesObject obj;

		public string name;

		public ChannelFormat channelFormat;

		public string shaderval;

		public ChannelMask channelmask;

		[SerializeField]
		private Color backgroundColor;

		public Texture png;

		[UMProperty(DisplayName = "Format", DefaultValue = (ChannelFormat)1918118485)]
		[UMMetadata("originalString", true)]
		public ChannelFormat ChannelFormat
		{
			get
			{
				return ChannelFormat.sRGB8;
			}
			set
			{
			}
		}

		[UMProperty(/*Could not decode attribute arguments.*/)]
		[ShaderValidationSet]
		public string ShaderVariable
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		[UMProperty(DisplayName = "Channel", DefaultValue = (ChannelMask)1918117973)]
		[UMMetadata("originalString", true)]
		public ChannelMask ChannelMask
		{
			get
			{
				return (ChannelMask)0;
			}
			set
			{
			}
		}

		public Color BackgroundColor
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

		public PixelFormat format
		{
			get
			{
				return PixelFormat.RGB24;
			}
		}

		internal string[] ShaderVariables
		{
			get
			{
				return null;
			}
		}

		[field: SerializeField]
		internal TexturePaintData PaintData { get; set; }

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

		public static ChannelFormat DefaultChannel(string channel)
		{
			return ChannelFormat.sRGB8;
		}

		public static Color DefaultBackgroundColor(string channel)
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			return default(Color);
		}

		public static bool IsColorChannel(string channel)
		{
			return false;
		}

		protected virtual void OnPropertyChanged(PropertyChangedEventArgs e)
		{
		}

		protected void InvokePropertyChangedEvent(string propertyName)
		{
		}
	}
}
