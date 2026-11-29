using UnityEngine;
using UnityEngine.Localization;

[CreateAssetMenu(fileName = "SuicideLocalization", menuName = "ScriptableObjects/Localizations/SuicideLocalization")]
public class SuicideLocalization : ScriptableObject
{
	[field: Header("Modal Dialog")]
	[field: SerializeField]
	public LocalizedString Title { get; private set; }

	[field: SerializeField]
	public LocalizedString Description { get; private set; }

	[field: SerializeField]
	public LocalizedString UnavailableStatus { get; private set; }

	[field: SerializeField]
	public LocalizedString Cooldown { get; private set; }
}
