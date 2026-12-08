using UnityEngine;
using TMPro;
using System;
using System.Linq;

public class TeachManager : MonoBehaviour
{
   // public static TeachManager instance;
    [SerializeField] private ObjectManager objectManager;

    private bool teachIsOn = false;


    public void SetObjectManager()
    {
        objectManager = GameObject.Find("overview-skeleton(Clone)").GetComponent<ObjectManager>();
        Debug.Log("Object initiate set in teach obj: " + objectManager);     
    }

    public void SetObjectManager(GameObject go)
    {
        objectManager = go.GetComponent<ObjectManager>();
        Debug.Log("Object initiate set in teach obj: " + objectManager);
    }

    public ObjectManager GetObjectManager()
    {
        return objectManager;
    }

    public bool IsTeachOn()
    {
        return teachIsOn;
    }


    public void OnRandomBoneClick()
    {
        Debug.Log("Object Initiate reference: " + objectManager);
        if (objectManager == null)
        {
            Debug.LogError("ObjectInitiate reference is null. Please ensure it is assigned in the Inspector.");
            return;
        }
        string randomObjectname = objectManager.GetRandomObjectName();
        Debug.Log("Random? " + randomObjectname);
        if(randomObjectname == null)
        {
            Debug.LogError("Random object name is null. Please check the ObjectInitiate script.");
            return;
        }
        if(randomObjectname.Equals(""))
        {
            Debug.LogError("Random object name is empty. Please check the ObjectInitiate script.");
            return;
        }
        Debug.Log("Random object name added: " + randomObjectname);

        UiInstance.instance.startRestartBtnTextField.text = "Restart";
        UiInstance.instance.exitButton.gameObject.SetActive(true);
        UiInstance.instance.randomBoneField.gameObject.SetActive(true);
        UiInstance.instance.userSelectedField.gameObject.SetActive(true);
        UiInstance.instance.successField.gameObject.SetActive(true);
        UiInstance.instance.randomBoneFieldLabel.gameObject.SetActive(true);
        UiInstance.instance.userSelectedFieldLabel.gameObject.SetActive(true);

        UiInstance.instance.randomBoneField.text = randomObjectname;
        Debug.Log("Is Teach On? " + teachIsOn);

        teachIsOn = true;
        objectManager.SetBonesToInitialPosition();

        UiInstance.instance.startRestartBtnTextField.text = "Restart";
        
    }

    public string GetRandomBoneName()
    {
        return UiInstance.instance.randomBoneField.text;
    }

    public void ExitTeachMode()
    {
        objectManager.SetBonesToInitialPosition();
        teachIsOn = false;
        UiInstance.instance.startRestartBtnTextField.text = "Start";
        UiInstance.instance.randomBoneField.gameObject.SetActive(false);
        UiInstance.instance.userSelectedField.gameObject.SetActive(false);
        UiInstance.instance.successField.gameObject.SetActive(false);
        UiInstance.instance.randomBoneFieldLabel.gameObject.SetActive(false);
        UiInstance.instance.userSelectedFieldLabel.gameObject.SetActive(false);
        UiInstance.instance.exitButton.gameObject.SetActive(false);
    }
}