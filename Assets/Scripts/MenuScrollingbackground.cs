using UnityEngine;

public class ManuScrollingbackground : MonoBehaviour
{
    public float scrollingSpeed = 0.5f;

    [SerializeField]
    private Renderer bgRenderer;

    private bool isScrolling = true;

    void Update()
    {
        if (!isScrolling) return;

        if (bgRenderer != null)
            bgRenderer.material.mainTextureOffset += new Vector2(0, scrollingSpeed * Time.deltaTime);
    }

    public void StopScrolling()
    {
        isScrolling = false;
    }
}