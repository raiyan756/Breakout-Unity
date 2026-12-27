using UnityEngine;
using UnityEngine.SceneManagement;

public sealed class DhakaDeliveryObjective : MonoBehaviour
{
    public DhakaMovement player;
    public Transform deliveryPoint;
    public float interactionRadius = 1.5f;

    public bool IsComplete { get; private set; }
    public float ElapsedSeconds { get; private set; }
    public float Distance => Vector3.Distance(player.transform.position,
        new Vector3(deliveryPoint.position.x, player.transform.position.y, deliveryPoint.position.z));
    public bool CanSubmit => !IsComplete && !player.IsPaused && Distance <= interactionRadius;

    private bool restarting;

    private void OnEnable() => player.InteractRequested += SubmitFromInput;
    private void OnDisable() => player.InteractRequested -= SubmitFromInput;

    private void Update()
    {
        if (!IsComplete && !player.IsPaused)
            ElapsedSeconds += Time.deltaTime;
    }

    private void SubmitFromInput() => TrySubmit();

    public bool TrySubmit()
    {
        if (!CanSubmit)
            return false;
        IsComplete = true;
        player.LockControls();
        return true;
    }

    public void Restart()
    {
        if (!IsComplete || restarting)
            return;
        restarting = true;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}
