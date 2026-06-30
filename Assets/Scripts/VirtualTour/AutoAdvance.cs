using UnityEngine;

public class AutoAdvance : MonoBehaviour
{
    [SerializeField] private float delay = 8f;

    private float timer;
    private bool paused;

    private SceneController sceneCtrl;
    private bool inited;

    private void Update()
    {
        if (!inited)
        {
            sceneCtrl = SceneController.Instance;
            inited = true;
        }

        if (paused || sceneCtrl == null || sceneCtrl.IsTransitioning)
            return;

        timer += Time.deltaTime;

        if (timer >= delay)
        {
            timer = 0f;
            if (sceneCtrl.CanGoNext())
                sceneCtrl.GoToNext();
        }
    }

    public void ResetTimer()
    {
        timer = 0f;
    }

    public void Pause()
    {
        paused = true;
    }

    public void Resume()
    {
        paused = false;
    }
}
