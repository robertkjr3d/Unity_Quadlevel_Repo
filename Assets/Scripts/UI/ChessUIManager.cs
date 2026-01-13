using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using DG.Tweening;
using UnityEngine.SceneManagement;

public class ChessUIManager : MonoBehaviour
{
	[SerializeField] private GameObject UIParent;

    [SerializeField] private Button restartButton;
	[SerializeField] private Text finishText;

	[Header("Check UI")]
	[SerializeField] private CanvasGroup checkParent;

	[Header("Castle Popup")]
	[SerializeField] CastlePopup castlePopup;

    internal void HideUI()
	{
		UIParent.SetActive(false);
	}

	public void OnExitGame()
    {
		SceneManager.LoadScene("MainMenu");
	}

    public void OnCheck()
    {
		StartCoroutine(OnCheckAnimation());
	}

	private IEnumerator OnCheckAnimation()
    {
		float speed = 0.35f;
		checkParent.DOFade(1f, speed).From(0f).SetEase(Ease.OutCubic);
		checkParent.GetComponent<RectTransform>().DOAnchorPos(Vector2.zero, speed).From(Vector2.down * 175f).SetEase(Ease.OutCubic);

		AudioManager.Instance.PlayCheckSound();

		yield return new WaitForSeconds(0.65f);

		checkParent.DOFade(0f, speed).From(1f).SetEase(Ease.InCubic);
		checkParent.GetComponent<RectTransform>().DOAnchorPos(Vector2.up * 50f, speed).SetEase(Ease.InCubic);
	}

    public void OnTurnOff()
    {
        UIParent.SetActive(false);
    }

    internal void OnGameFinished(string winner)
	{
		UIParent.SetActive(true);

		AudioManager.Instance.PlayCheckmateSound();

		finishText.text = string.Format("{0}", winner);
	}
}
