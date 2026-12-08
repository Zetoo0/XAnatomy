using Unity.VisualScripting;
using UnityEngine;

public class UiInstance : MonoBehaviour
{
    public static UiInstance instance;

    void Awake()
    {
        instance = this;
        startRestartBtnTextField.text = "Start";
    }

   // public TMPro.TMP_Text nameField;
    public TMPro.TMP_Text randomBoneField;
    public TMPro.TMP_Text randomBoneFieldLabel;
    public TMPro.TMP_Text userSelectedField;
    public TMPro.TMP_Text userSelectedFieldLabel;
    public TMPro.TMP_Text successField;
    public Vector3 selectedObjectCurrentPosition;
    public BoneController testBoneController;
    public TMPro.TMP_Text startRestartBtnTextField;
    public UnityEngine.UI.Button exitButton;
}
