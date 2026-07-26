using UnityEngine;

public class FrogAnimationController : MonoBehaviour
{
    public Animator frogAnimator;

    public void OpenSkin()
    {
        Debug.Log("OpenSkin() called");
        frogAnimator.SetTrigger("Skin_Open");
    }
    public void OpenMuscle()
    {
        frogAnimator.SetTrigger("Muscle_Open");
    }
    /*private void Update()
    {
        if (Input.GetKeyDown(KeyCode.K))
        {
            OpenSkin();
        }
    }*/
    [ContextMenu("Test Skin Open")]
    private void TestSkinOpen()
    {
        OpenSkin();
    }
}    