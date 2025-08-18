using UnityEngine;
using DG.Tweening;
using UnityEngine.Events;

public class Car : MonoBehaviour
{
    public Route route;

    public Transform bottomTransform;
    public Transform bodyTransform;
    [SerializeField] MeshRenderer meshRenderer;
    [SerializeField] ParticleSystem smokeFX;
    [SerializeField] Rigidbody rb;
    [SerializeField] float danceValue;
    [SerializeField] float durationMultiplier;


    private void Start()
    {
        bodyTransform.DOLocalMoveY(danceValue, .1f)
            .SetLoops(-1, LoopType.Yoyo)
            .SetEase(Ease.Linear);
    }

    private void OnCollisionEnter(Collision collision)
    {
        if(collision.transform.TryGetComponent(out Car otherCar))
        {
            StopDancingAnim();
            rb.DOKill(false);

            //Add Explosion:
            Vector3 hitPoint = collision.contacts[0].point;
            AddExplosionForce(hitPoint);

            smokeFX.Play();
            Game.Instance.OnCarCollision?.Invoke();
        }
    }

    private void AddExplosionForce(Vector3 point)
    {
        rb.AddExplosionForce(400f, point, 3f);
        rb.AddForceAtPosition(Vector3.up * 2f, point, ForceMode.Impulse); // ? FIXED
        rb.AddTorque(new Vector3(GetRandomAngle(), GetRandomAngle(), GetRandomAngle()));
    }


    private float GetRandomAngle()
    {
        float angle = 10f;
        float rand = Random.value;
        return rand > .5f ? angle : -angle;
    }

    public void Move(Vector3[] path)
    {
        rb.DOLocalPath(path, 2f * durationMultiplier * path.Length)
             .SetLookAt(0.01f, -transform.forward)
            .SetEase(Ease.Linear);
    }


    public void StopDancingAnim()
    {
        bodyTransform.DOKill(true);
    }


    public void SetColor(Color color)
    {
        meshRenderer.material.color = color;

    }
}
