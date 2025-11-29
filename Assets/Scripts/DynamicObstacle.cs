using System.Collections;
using UnityEngine;

public class DynamicObstacle : MonoBehaviour
{
    public float startTime = 0;
    public float coolDown;
    private Animator animator;
    private Renderer thisRenderer;
    public Color disableColor;
    public Color activeColor;

    void Start()
    {
        animator = GetComponent<Animator>();
        thisRenderer = transform.GetChild(0).GetComponent<Renderer>();
        StartCoroutine(ActivationLoop());
    }
    IEnumerator ActivationLoop()
    {
        activeColor = thisRenderer.material.color;
        while (true)
        {
            yield return new WaitForSeconds(startTime);
            animator.SetBool("IsActive", true);
            yield return new WaitForSeconds(0.2f);
            float waitTime;
            AnimatorClipInfo[] info = animator.GetCurrentAnimatorClipInfo(0);
            waitTime = info[0].clip.length;
            thisRenderer.material.color = activeColor;
            yield return new WaitForSeconds(waitTime);
            animator.SetBool("IsActive", false);
            thisRenderer.material.color = disableColor;
            yield return new WaitForSeconds(coolDown);
        }
    }

}
