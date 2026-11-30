using System;
using System.Runtime.InteropServices;
using UnityEngine;

namespace Utils.WwiseTPSO.Runtime.AudioInput
{
	public static class AkAudioInput
	{
		private const string _soundEngineLibrary = "AkUnitySoundEngine";

		private static readonly AkCallbackManager.EventCallback _onEventCallback;

		public static void PostAudioBuffer(string eventName, GameObject gameObject, AudioInputBuffer audioBuffer)
		{
		}

		private static bool Bind(uint playingId, AudioInputBuffer audioBuffer)
		{
			return false;
		}

		private static void OnEventCallback(object cookie, AkCallbackType type, AkCallbackInfo callbackInfo)
		{
		}

		private static void Unbind(uint playingId)
		{
		}

		[PreserveSig]
		private static extern void SetAudioInputCallbacks(IntPtr getAudioSamples, IntPtr getAudioFormat);
	}
}
