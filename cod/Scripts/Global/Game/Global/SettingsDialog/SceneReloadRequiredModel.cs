using System.Collections.Generic;
using Game.Global.Settings;

namespace Game.Global.SettingsDialog
{
	public class SceneReloadRequiredModel
	{
		private interface ITrackedSetting
		{
			bool HasChanged { get; }

			void Capture();
		}

		private class TrackedSetting<TValue> : ITrackedSetting
		{
			private readonly IChangeBufferValue<TValue> _value;

			private TValue _capturedValue;

			public bool HasChanged
			{
				get
				{
					return false;
				}
			}

			public TrackedSetting(IChangeBufferValue<TValue> value)
			{
			}

			public void Capture()
			{
			}
		}

		private readonly List<ITrackedSetting> _trackedSettings;

		public bool IsSceneReloadRequired
		{
			get
			{
				return false;
			}
		}

		public void Track<TValue>(IChangeBufferValue<TValue> value)
		{
		}

		public void CaptureSnapshot()
		{
		}

		public void Clear()
		{
		}
	}
}
