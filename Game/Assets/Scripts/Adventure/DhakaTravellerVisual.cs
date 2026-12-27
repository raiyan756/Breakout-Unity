using UnityEngine;

public sealed class DhakaTravellerVisual : MonoBehaviour
{
    public Transform leftLeg, rightLeg, leftArm, rightArm;
    private Vector3 previous;
    private float phase;

    private void Start() => previous = transform.position;
    private void LateUpdate()
    {
        float speed = Vector3.Distance(previous, transform.position) / Mathf.Max(Time.deltaTime, .001f);
        previous = transform.position;
        bool walking = speed > .2f && speed < 20;
        if (walking) phase += Time.deltaTime * 9;
        float angle = walking ? Mathf.Sin(phase) * 28 : 0;
        leftLeg.localRotation = Quaternion.Euler(angle, 0, 0);
        rightLeg.localRotation = Quaternion.Euler(-angle, 0, 0);
        leftArm.localRotation = Quaternion.Euler(-angle * .7f, 0, 0);
        rightArm.localRotation = Quaternion.Euler(angle * .7f, 0, 0);
    }
}
