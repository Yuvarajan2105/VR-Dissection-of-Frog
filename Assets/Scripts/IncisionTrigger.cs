using UnityEngine;

public class IncisionTrigger : MonoBehaviour
{
    public FrogAnimationController frogController;

    public enum IncisionType
    {
        Skin,
        Muscle
    }
    public IncisionType incisionType;

    private void OnTriggerEnter(Collider other)
    {
        Debug.Log("Trigger entered by: " + other.name);
        if(other.CompareTag("IncisionTool"))
        {
            if (incisionType == IncisionType.Skin)
            {
                frogController.OpenSkin();
            }

            if (incisionType == IncisionType.Muscle)
            {
                Debug.Log("Muscle trigger activated");
                frogController.OpenMuscle();
            }

        }
    }
}