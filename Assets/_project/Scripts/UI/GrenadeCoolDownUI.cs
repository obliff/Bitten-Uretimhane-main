using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

public class GrenadeCoolDownUI : MonoBehaviour
{
    public Image fillBar;
    private CanvasGroup _canvasGroup;

    private void Awake()
    {
        _canvasGroup = GetComponent<CanvasGroup>();
    }

    public void Show()
    {
        gameObject.SetActive(true);
        _canvasGroup.DOFade(1, .2f);
    }

    public void Hide()
    {
        _canvasGroup.DOFade(0, .2f).OnComplete(() => gameObject.SetActive(false));
    }
    public void SetFillBar(float ratio)
    {
        fillBar.fillAmount = ratio;
        if (ratio > .99f)
        {
            fillBar.color = Color.green;
        }
        else
        {
            fillBar.color = Color.red;
        }
    }
}
