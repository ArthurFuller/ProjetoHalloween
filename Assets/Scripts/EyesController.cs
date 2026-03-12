using System.Collections;
using UnityEngine;

public class EyesController : MonoBehaviour
{

    public Animator animator;

    void Start()
    {
        StartCoroutine(EyesAnimation());
    }

    IEnumerator EyesAnimation()
    {

        float delay = Random.Range(2f, 6f);
        yield return new WaitForSeconds(delay);

        animator.Play("EyesController", 0, 0f);

        StartCoroutine(EyesAnimation());
    }

}
