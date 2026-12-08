using System;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem.XR;

public class BoneController : MonoBehaviour
{

    private Renderer boneRenderer;

    private MaterialPropertyBlock boneMaterialPropertyBlock;
    private UnityEngine.Vector3 objectBasePosition;
    private UnityEngine.Quaternion objectBaseRotation;
    private UnityEngine.Vector3 objectUnselectedPosition;
    private bool objectGrabbedAndNotInPlace = false;
    [SerializeField] LineRenderer lineRenderer;
    [SerializeField] TMPro.TMP_Text label;

    bool isLabelVisible = false;


    void Awake()
    {
        this.boneMaterialPropertyBlock = new MaterialPropertyBlock();
        this.objectBasePosition = this.transform.position;
        CreateLabel();
    } 

    public void SetBoneRenderer(Renderer renderer)
    {
        this.boneRenderer = renderer;
    }

    public void SetColor(Color color)
    {
        Debug.Log($"Setting color of bone '{gameObject.name}' to {color}.");
        this.boneMaterialPropertyBlock.Clear();
        this.boneMaterialPropertyBlock.SetColor("_BaseColor", color);
        this.boneRenderer.SetPropertyBlock(boneMaterialPropertyBlock);    
    }

    public void SetObjectUnselectedPosition(UnityEngine.Vector3 newPos)
    {
        this.objectUnselectedPosition = newPos;

    }

    public void ChangeObjectGrabAndNotInPlace(bool b)
    {
        this.objectGrabbedAndNotInPlace = b;
    }

    public bool GetObjectGrabAndNotInPlace()
    {
        return this.objectGrabbedAndNotInPlace;
    }

    public void SetObjectBasePosition(UnityEngine.Vector3 pos, UnityEngine.Quaternion rot)
    {
        this.objectBasePosition = pos;
        this.objectBaseRotation = rot;
    }

    public UnityEngine.Vector3 GetObjectBasePosition()
    {
        return this.objectBasePosition;
    }

    public UnityEngine.Quaternion GetObjectBaseRotation()
    {
        return this.objectBaseRotation;
    }

    public void CheckIfChangedPosIsNearEnough()
    {
        if(this.objectGrabbedAndNotInPlace && UnityEngine.Vector3.Distance(this.objectUnselectedPosition, this.objectBasePosition) < 0.1f)
        {
            Debug.Log("Its pretty near lets set it back to the original position");
            this.transform.position = this.objectBasePosition;   
            this.transform.rotation = this.objectBaseRotation; 
            this.ChangeObjectGrabAndNotInPlace(false);
        }
    }

    public void CreateLine()
    {
        var lineObj = new GameObject("LLine");
        lineObj.transform.SetParent(transform, false);

        this.lineRenderer = lineObj.AddComponent<LineRenderer>();
        this.lineRenderer.positionCount = 2;
        this.lineRenderer.useWorldSpace = true;
        this.lineRenderer.startWidth = 0.1f;
        this.lineRenderer.startColor = Color.white;
        this.lineRenderer.endColor = Color.white;
    }

    public void UpdateLine()
    {
        UnityEngine.Vector3 start = transform.position;
        UnityEngine.Vector3 end = start + Camera.main.transform.right * 0.10f + Camera.main.transform.up * 0.5f;

        //lineRenderer.SetPosition(0,start);
        //lineRenderer.SetPosition(1,end);

        this.label.transform.position = end + Camera.main.transform.right * 0.1f;
        this.label.transform.rotation = Quaternion.LookRotation(this.label.transform.position - Camera.main.transform.position, Camera.main.transform.up);
    }

    public void CreateLabel()
    {
        var go = new GameObject("LabelText");
        go.transform.SetParent(transform, false);

        this.label = go.AddComponent<TextMeshPro>();  // world-space TMP
        this.label.fontSize = 0.1f;          // TMP world-space léptékhez igazítva
        this.label.alignment = TextAlignmentOptions.Left;
        this.label.color = Color.white;
        this.label.rectTransform.sizeDelta = new UnityEngine.Vector2(0.1f, 0.1f);
        this.label.transform.localScale = UnityEngine.Vector3.one * 0.1f;
    }

    void LateUpdate()
    {
        if (isLabelVisible)
        {
            UpdateLine();
        }
    }

    public void Show(string name)
    {
        label.text = name;
        Debug.Log("labellának neve: " + name);
        SetVisible(true);
        UpdateLine();      
    }

    public void Hide()
    {
        SetVisible(false);
    }

    public void SetVisible(bool vis)
    {
       // lineRenderer.enabled = vis;
        this.label.enabled = vis;
    }

}
