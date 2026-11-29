using System.Text;
using TMPro;
using UnityEngine;

public class TexturesStreamingDebugger : MonoBehaviour
{
	private const int _byteToMegaByte = 1048576;

	[SerializeField]
	private TextMeshProUGUI _texturesInfo;

	private readonly StringBuilder _stringBuilder;

	private void Awake()
	{
	}

	private void Update()
	{
	}
}
