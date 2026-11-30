using System;
using UnityEngine;

namespace Game.Start
{
	[Serializable]
	public class EosOptions
	{
		[SerializeField]
		public string ProductId;

		[SerializeField]
		public string SandboxId;

		[SerializeField]
		public string DeploymentId;

		[Space]
		[SerializeField]
		public bool HasAntiCheat;

		[SerializeField]
		public bool HasVoiceChat;

		[SerializeField]
		public bool IsLogsEnabled;
	}
}
