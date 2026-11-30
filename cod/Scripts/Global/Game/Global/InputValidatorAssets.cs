using Content.ContentWrappers;
using UI.InputValidators;
using UnityEngine;
using UnityEngine.AddressableAssets;

namespace Game.Global
{
	public class InputValidatorAssets : ScriptableObject, ISerializationCallbackReceiver
	{
		[SerializeField]
		private AssetReference _whitespacesTrimName;

		[SerializeField]
		private AssetReference _whitespacesTrimTag;

		[SerializeField]
		private AssetReference _whitespacesTrimEmail;

		[SerializeField]
		private AssetReference _realmId;

		[SerializeField]
		private AssetReference _onlyDigit;

		public InstantiateLoadedContent<WhitespacesTrimInputValidator> WhitespacesTrimName { get; private set; }

		public InstantiateLoadedContent<NoWhitespacesTrimInputValidator> WhitespacesTrimTag { get; private set; }

		public InstantiateLoadedContent<NoWhitespacesTrimInputValidator> WhitespacesTrimEmail { get; private set; }

		public InstantiateLoadedContent<RealmIdInputValidator> RealmId { get; private set; }

		public InstantiateLoadedContent<OnlyDigitInputValidator> OnlyDigit { get; private set; }

		public void OnBeforeSerialize()
		{
		}

		public void OnAfterDeserialize()
		{
		}
	}
}
