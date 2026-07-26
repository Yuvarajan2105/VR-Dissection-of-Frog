using UnityEngine;
public class FlapController : MonoBehaviour
{
    public Animator animator;

    public void OpenFlap()
    {
        animator.SetTrigger("IncisionComplete");
    }
    public void CloseFlap()
    {
        animator.SetFloat("OpenAmount",0f);
    }
}