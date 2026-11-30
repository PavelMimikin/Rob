namespace Tripolygon.UModelerX.Runtime
{
	public class ShaderChannelEntry
	{
		public string channelName;

		public string shaderProperty;

		public ChannelMask mask;

		public ChannelFormat format;

		public string scalarProperty;

		public bool invertValue;

		public ShaderChannelEntry(string channelName, string shaderProperty, ChannelMask mask, ChannelFormat format = ChannelFormat.L8, string scalarProperty = null, bool invertValue = false)
		{
		}
	}
}
