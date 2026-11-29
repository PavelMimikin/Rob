using UI;
using UnityEngine;

namespace Game.Global;

[CreateAssetMenu(fileName = "NicknameValidationDescription", menuName = "ScriptableObjects/NicknameValidationDescription")]
public class NicknameValidationDescription : ScriptableObject
{
	[SerializeField]
	private Text _empty;

	[SerializeField]
	private Text _invalidLength;

	[SerializeField]
	private Text _containsOnlyNumbers;

	[SerializeField]
	private Text _firstOrLastCharAreSpace;

	[SerializeField]
	private Text _moreThanTwoSpacesInRow;

	[SerializeField]
	private Text _containsSpecialSymbols;

	[SerializeField]
	private Text _internalError;

	public Text Empty => null;

	public Text InvalidLength => null;

	public Text ContainsOnlyNumbers => null;

	public Text FirstOrLastCharAreSpace => null;

	public Text MoreThanTwoSpacesInRow => null;

	public Text ContainsSpecialSymbols => null;

	public Text InternalError => null;
}
