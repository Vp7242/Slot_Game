using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class Reel : MonoBehaviour
{
    [SerializeField] private Image[] cells; // exactly 4
    [SerializeField] private float spacing = 100f;
    [SerializeField] private int loops = 3;

    // Accelerate, cruise, overshoot slightly, settle
    private readonly AnimationCurve curve = new AnimationCurve(
        new Keyframe(0f, 0f, 0f, 0f),
        new Keyframe(0.25f, 0.2f, 1.5f, 1.5f),
        new Keyframe(0.7f, 0.85f, 1.2f, 1.2f),
        new Keyframe(0.88f, 1.008f, 0f, 0f),
        new Keyframe(1f, 1f, 0f, 0f)
    );

    private List<SymbolData> strip;
    private float position; // measured in symbols

    public int Length => strip.Count;

    public SymbolData SymbolAt(int index) => strip[(index % Length + Length) % Length];

    public void Init(List<SymbolData> newStrip, int startIndex)
    {
        strip = newStrip;
        position = startIndex;
        Draw();
    }

    public IEnumerator Spin(int stopIndex, float duration)
    {
        float start = position;
        float end = loops * Length + stopIndex;

        for (float t = 0f; t < duration; t += Time.deltaTime)
        {
            position = Mathf.LerpUnclamped(start, end, curve.Evaluate(t / duration));
            Draw();
            yield return null;
        }

        position = stopIndex;
        Draw();
    }

    private void Draw()
    {
        int baseIndex = Mathf.FloorToInt(position);
        float fraction = position - baseIndex;

        for (int i = 0; i < cells.Length; i++)
        {
            int offset = i - 1; // one below, centre, two above
            cells[i].sprite = SymbolAt(baseIndex + offset).sprite;
            cells[i].rectTransform.anchoredPosition =
                new Vector2(0f, (offset - fraction) * spacing);
        }
    }
}