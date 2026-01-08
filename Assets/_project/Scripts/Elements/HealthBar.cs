using UnityEngine;
using DG.Tweening;

public class HealthBar : MonoBehaviour
{
    public Transform fillBarPivot;
    private void Start()
    {
        gameObject.SetActive(false);
    }
    public void SetFillAmount(float ratio)
    {
        ratio = Mathf.Clamp(ratio, 0, 1);
        if (ratio == 0 || ratio == 1)
        {
            gameObject.SetActive(false);
        }
        else
        {
            fillBarPivot.DOKill();
            fillBarPivot.DOScaleX(ratio, .3f);
            gameObject.SetActive(true);
        }
    }

    private void LateUpdate()
    {
        transform.LookAt(Camera.main.transform.position);
    }

    private void OnDestroy()
    {
        fillBarPivot.DOKill();
    }
}
