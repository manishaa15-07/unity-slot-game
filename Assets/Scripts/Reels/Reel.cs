using System;
using System.Collections;
using UnityEngine;
using UnityEngine.UI;

/// <summary>A looping strip. 'position' counts symbols; whole numbers sit on the payline.</summary>
public class Reel : MonoBehaviour
{
    [SerializeField] private SymbolData[] strip;
    [SerializeField] private Image[] cells;
    [SerializeField] private float cellHeight = 92f;

    // Speeds up, overshoots slightly, then settles.
    private readonly AnimationCurve easing = new AnimationCurve(
        new Keyframe(0f, 0f, 0f, 0f), new Keyframe(0.85f, 1.012f, 0f, 0f), new Keyframe(1f, 1f, 0f, 0f));
    private float position;

    public int Length => strip.Length;
    public SymbolData SymbolAt(int index) => strip[Wrap(index)];

    private void Start() => Render(0f);

    public IEnumerator SpinTo(int target, int loops, float duration, Action onStop)
    {
        int current = Mathf.RoundToInt(position);
        float end = current + loops * Length + Wrap(target - current);

        for (float t = 0f; t < duration; t += Time.deltaTime)
        {
            float next = Mathf.LerpUnclamped(current, end, easing.Evaluate(t / duration));
            float speed = Mathf.Abs(next - position) / Mathf.Max(Time.deltaTime, 0.001f);
            position = next;
            Render(Mathf.Clamp01(speed / 25f));
            yield return null;
        }
        position = target;   // exact landing, no float drift
        Render(0f);
        onStop?.Invoke();
    }

    private void Render(float blur)
    {
        int baseIndex = Mathf.FloorToInt(position);
        float fraction = position - baseIndex;
        for (int i = 0; i < cells.Length; i++)
        {
            int offset = i - cells.Length / 2;
            cells[i].sprite = SymbolAt(baseIndex + offset).Sprite;
            cells[i].rectTransform.anchoredPosition = new Vector2(0f, (offset - fraction) * cellHeight);
            cells[i].rectTransform.localScale = new Vector3(1f, 1f + 0.3f * blur, 1f);
        }
    }

    private int Wrap(int i) => (i % Length + Length) % Length;
}
