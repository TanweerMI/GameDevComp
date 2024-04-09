using UnityEngine;

public class Demo : MonoBehaviour
{
    public ProgressBar Pb;
    public ProgressBarCircle PbC;

    private void Start()
    {
        // Ensure that ProgressBar and ProgressBarCircle are properly assigned
        if (Pb == null || PbC == null)
        {
            Debug.LogError("One or more progress bars are not assigned in the inspector.");
            return;
        }

        Pb.BarValue = 50;
        PbC.BarValue = 50;
    }

    void FixedUpdate()
    {
        if (Input.GetKey(KeyCode.KeypadPlus))
        {
            Pb.BarValue += 1;
            PbC.BarValue += 1;
        }

        if (Input.GetKey(KeyCode.KeypadMinus))
        {
            Pb.BarValue -= 1;
            PbC.BarValue -= 1;
        }
    }
}
