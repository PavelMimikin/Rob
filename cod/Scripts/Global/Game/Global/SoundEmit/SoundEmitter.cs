using AK.Wwise;
using Content;
using Core;
using UnityEngine;

namespace Game.Global.SoundEmit
{
	public class SoundEmitter
	{
		private readonly IComponentInstantiateContent<SoundEmitterView> _content;

		private readonly AkCallbackManager.EventCallback _onEventEnded;

		public SoundEmitter(IComponentInstantiateContent<SoundEmitterView> content)
		{
		}

		public void Post(Event soundEvent, Transform parentTransform, Switch soundSwitch = null)
		{
		}

		public void Post(Event soundEvent, Vector3 position, Switch soundSwitch = null, Vector3 forward = default(Vector3))
		{
		}

		private static void OnEventEnded(object in_cookie, AkCallbackType in_type, AkCallbackInfo in_info)
		{
		}

		public void InterruptPost(Event soundEvent, Vector3 position, IRegisterDisposable registerDisposable)
		{
		}
	}
}
