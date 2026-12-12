using System.Collections;
using UnityEngine;

/// <summary>
/// 방 이동 시 화면 페이드 (HUD의 검은 이미지)
/// </summary>
[RequireComponent(typeof(CanvasGroup))]
public class ScreenFader : MonoBehaviour
{
    [SerializeField] private float duration = 0.25f;

    private CanvasGroup _group;

    private void Awake()
    {
        _group = GetComponent<CanvasGroup>();
        _group.alpha = 0f;
        _group.blocksRaycasts = false;
    }

    public IEnumerator FadeOut() => Fade(1f);
    public IEnumerator FadeIn() => Fade(0f);

    private IEnumerator Fade(float target)
    {
        float start = _group.alpha;
        for (float t = 0f; t < duration; t += Time.unscaledDeltaTime)
        {
            _group.alpha = Mathf.Lerp(start, target, t / duration);
            yield return null;
        }
        _group.alpha = target;
    }
}
