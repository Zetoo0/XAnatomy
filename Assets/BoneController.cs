using System;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem.XR;

public class BoneController : MonoBehaviour
{

    private Renderer boneRenderer;

    private MaterialPropertyBlock boneMaterialPropertyBlock;
    private UnityEngine.Vector3 objectBasePosition;
    private UnityEngine.Vector3 objectUnselectedPosition;
    private bool objectGrabbedAndNotInPlace = false;
    [SerializeField] LineRenderer lineRenderer;
    [SerializeField] TMPro.TMP_Text label;

    bool isLabelVisible = false;


    void Awake()
    {
        this.boneMaterialPropertyBlock = new MaterialPropertyBlock();
        this.objectBasePosition = this.transform.position;
       // CreateLine();
        CreateLabel();
    } 

    public void SetBoneRenderer(Renderer renderer)
    {
        this.boneRenderer = renderer;
    }

    void Update()
    {
        /*if(this.objectGrabbedAndNotInPlace && UnityEngine.Vector3.Distance(objectUnselectedPosition, objectBasePosition) <= 0.1f)
        {
            Debug.Log("Its pretty near lets set it back to the original position");
            this.transform.position = this.objectBasePosition;    
            this.ChangeObjectGrabAndNotInPlace(false); 
        }*/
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

    public void SetObjectBasePosition(UnityEngine.Vector3 pos)
    {
        objectBasePosition = pos;
    }

    public UnityEngine.Vector3 GetObjectBasePosition()
    {
        return this.objectBasePosition;
    }

    public void CheckIfChangedPosIsNearEnough()
    {
        if(this.objectGrabbedAndNotInPlace && UnityEngine.Vector3.Distance(this.objectUnselectedPosition, this.objectBasePosition) < 0.1f)
        {
            Debug.Log("Its pretty near lets set it back to the original position");
            this.transform.position = this.objectBasePosition;    
            this.ChangeObjectGrabAndNotInPlace(false);
        }
    }

    public void CreateLine()
    {
        var lineObj = new GameObject("LLine");
        lineObj.transform.SetParent(transform, false);

        lineRenderer = lineObj.AddComponent<LineRenderer>();
        lineRenderer.positionCount = 2;
        lineRenderer.useWorldSpace = true;
        lineRenderer.startWidth = 0.1f;
        lineRenderer.startColor = Color.white;
        lineRenderer.endColor = Color.white;
    }

    public void UpdateLine()
    {
        UnityEngine.Vector3 start = transform.position;
        UnityEngine.Vector3 end = start + Camera.main.transform.right * 0.10f + Camera.main.transform.up * 0.5f;

        //lineRenderer.SetPosition(0,start);
        //lineRenderer.SetPosition(1,end);

        label.transform.position = end + Camera.main.transform.right * 0.1f;
        label.transform.rotation = Quaternion.LookRotation(label.transform.position - Camera.main.transform.position, Camera.main.transform.up);
    }

    public void CreateLabel()
    {
        var go = new GameObject("LabelText");
        go.transform.SetParent(transform, false);

        label = go.AddComponent<TextMeshPro>();  // world-space TMP
        label.fontSize = 0.1f;          // TMP world-space léptékhez igazítva
        label.alignment = TextAlignmentOptions.Left;
        label.color = Color.white;
        label.rectTransform.sizeDelta = new UnityEngine.Vector2(0.1f, 0.1f);
        label.transform.localScale = UnityEngine.Vector3.one * 0.1f;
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
        label.enabled = vis;
    }

}
