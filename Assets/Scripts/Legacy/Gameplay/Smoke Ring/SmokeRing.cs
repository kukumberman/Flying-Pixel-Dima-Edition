using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SmokeRing : MonoBehaviour
{
    [SerializeField] private Animator animator = null;

    public void Appear()
    {
        float angle = Random.Range(0, 360);
        transform.rotation = Quaternion.AngleAxis(angle, Vector3.forward);

        //to do: play animation
        animator.gameObject.SetActive(true);
        animator.SetTrigger("Active");
    }

    public void Hide()
    {
        animator.gameObject.SetActive(false);
    }
}
