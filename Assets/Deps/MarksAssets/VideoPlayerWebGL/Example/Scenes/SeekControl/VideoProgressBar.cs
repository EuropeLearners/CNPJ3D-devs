using MarksAssets.VideoPlayerWebGL;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using UnityEngine.Video;

public class VideoProgressBar : MonoBehaviour, IDragHandler, IPointerDownHandler {
    [SerializeField]
    private VideoPlayerWebGL videoPlayer;

    [SerializeField]
    private Image progress;

    private void Update() {
        progress.fillAmount = (float)(videoPlayer.Time() / videoPlayer.Length());
    }

    public void OnDrag(PointerEventData eventData) {
        TrySkip(eventData);
    }

    public void OnPointerDown(PointerEventData eventData) {
        TrySkip(eventData);
    }

    private void TrySkip(PointerEventData eventData) {
        Vector2 localPoint;
        if (RectTransformUtility.ScreenPointToLocalPointInRectangle(
            progress.rectTransform, eventData.position, null, out localPoint)) {
            float pct = Mathf.InverseLerp(progress.rectTransform.rect.xMin, progress.rectTransform.rect.xMax, localPoint.x);
            SkipToPercent(pct);
        }
    }

    private void SkipToPercent(float pct) {
        videoPlayer.Time(videoPlayer.Length() * pct);
    }
}