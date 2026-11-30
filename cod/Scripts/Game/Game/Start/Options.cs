using System.Collections.Generic;
using UnityEngine;
using Utils.SymbolicLinks;

namespace Game.Start
{
	public class Options : ScriptableObject
	{
		[SerializeField]
		[Header("Remote server")]
		public bool UseRemoteServer;

		[SerializeField]
		public bool UseLocalConfigUrl;

		[SerializeField]
		public List<string> ConfigUrls;

		[SerializeField]
		[Header("Stats")]
		public bool UseFrameStatistic;

		[SerializeField]
		[Header("Storage")]
		public string GameSettingsFileName;

		[SerializeField]
		public string PlayerPrefsFileName;

		[SerializeField]
		[Header("Deploy")]
		public int BuildNumber;

		[SerializeField]
		public string Environment;

		[SerializeField]
		[Header("Authorization")]
		public bool UseMultipleAuthorizationSetups;

		[SerializeField]
		public AuthorizationSetup SingleSetup;

		[SerializeField]
		public AuthorizationSetup[] MultipleSetup;

		[SerializeField]
		public SymbolicLinkFolders FoldersAsset;

		[Header("Analytics")]
		[SerializeField]
		public string[] FluentAddresses;

		[SerializeField]
		public string FluentToken;

		[Space]
		[SerializeField]
		public string DevToDevToken;

		[Space]
		[SerializeField]
		[TextArea]
		public string ClientBuildInspectorPublicKey;

		[Header("AppsFlyer")]
		[SerializeField]
		public bool Sandbox;

		[Header("Epic Online Services")]
		[SerializeField]
		public EosOptions EosOptions;

		public bool HasFluent
		{
			get
			{
				return false;
			}
		}

		public bool HasDevToDev
		{
			get
			{
				return false;
			}
		}
	}
}
