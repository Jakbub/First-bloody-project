using UnityEngine;
using UnityEngine.SocialPlatforms.Impl;
using UnityEngine.UI;
using TMPro;

public class ScrollingBackground : MonoBehaviour
{
    public float sctrollingspeed = 0.5f;
    public TMP_Text distanceText;
    private float totalDistance = 0f;
    float morescore = 50f;
    private bool isScrolling = true;

    [SerializeField]
    private Renderer bgRenderer;

    void Update()
    {
        if (!isScrolling) return;
        bgRenderer.material.mainTextureOffset += new Vector2(0, sctrollingspeed * Time.deltaTime);
        totalDistance += sctrollingspeed * Time.deltaTime * morescore;
        distanceText.text = Mathf.FloorToInt(totalDistance).ToString();

    }

    public void StopScrolling()
    {
        isScrolling = false;
    }
}
