using UnityEngine;
using UnityEngine.UI;

public class HeartBar : MonoBehaviour
{
    public Slider slider;
    public Image image;
    public Sprite[] frames;
    public int framesPerStep = 3;
    public float framesPerSecond = 15f;

    private float currentFrame;

    void Update()
    {
        if (frames.Length == 0)
        {
            return;
        }

        int lastFrame = frames.Length - 1;
        int steps = Mathf.Max(lastFrame / framesPerStep, 1);
        int stepsLeft = Mathf.CeilToInt(slider.normalizedValue * steps - 0.001f);
        int targetFrame = slider.normalizedValue <= 0f ? lastFrame : (steps - stepsLeft) * framesPerStep;

        currentFrame = Mathf.MoveTowards(currentFrame, targetFrame, framesPerSecond * Time.deltaTime);
        image.sprite = frames[Mathf.Clamp(Mathf.RoundToInt(currentFrame), 0, lastFrame)];
    }
}