using UnityEngine;

public class PileProgressBar : MonoBehaviour
{
    [SerializeField] private GameObject progressBar;
    [SerializeField] private SpriteRenderer fill;

    private Pile pile;
    private float fullWidth;
    private Vector3 initialFillPosition;

    private void Awake()
    {
        pile = GetComponent<Pile>();

        fullWidth = fill.size.x;
        initialFillPosition = fill.transform.localPosition;

        progressBar.SetActive(false);
    }

    private void OnEnable()
    {
        pile.CleaningStarted += Show;
        pile.CleaningProgressChanged += UpdateProgress;
        pile.CleaningStopped += Hide;
    }

    private void OnDisable()
    {
        pile.CleaningStarted -= Show;
        pile.CleaningProgressChanged -= UpdateProgress;
        pile.CleaningStopped -= Hide;
    }

    private void Show()
    {
        progressBar.SetActive(true);
        UpdateProgress(0f);
    }

    private void UpdateProgress(float progress)
    {
        progress = Mathf.Clamp01(progress);

        float currentWidth = fullWidth * progress;

        Vector2 size = fill.size;
        size.x = currentWidth;
        fill.size = size;

        Vector3 position = initialFillPosition;
        position.x -= (fullWidth - currentWidth) / 2f;

        fill.transform.localPosition = position;
        fill.enabled = progress > 0f;
    }

    private void Hide()
    {
        progressBar.SetActive(false);

        Vector2 size = fill.size;
        size.x = fullWidth;
        fill.size = size;

        fill.transform.localPosition = initialFillPosition;
        fill.enabled = true;
    }
}
