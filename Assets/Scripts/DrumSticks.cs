using UnityEngine;

// 1-2: 양손 컨트롤러에 드럼 스틱을 붙인다.
// 충돌체는 일부러 없앤다 (스틱으로 코인을 먹으면 규칙 위반이니까).
public class DrumSticks : MonoBehaviour
{
    [Header("스틱 크기 (단위: m)")]
    public float stickLength = 0.40f;     // 손에서 스틱 끝까지
    public float backLength = 0.05f;      // 손 뒤로 튀어나온 부분
    public float stickThickness = 0.015f; // 스틱 굵기
    public float tipSize = 0.035f;        // 끝 공 크기

    [Header("스틱 기울기 (도). 값이 클수록 끝이 아래로")]
    public float stickPitch = 20f;

    [Header("색")]
    public Color stickColor = new Color(0.85f, 0.65f, 0.4f);
    public Color tipColor = new Color(1f, 0.95f, 0.6f);

    // 다음 단계(치기 판정)에서 쓸 스틱 끝 위치
    [HideInInspector] public Transform leftTip, rightTip;

    void Start()
    {
        // 컨트롤러 위치를 알려주는 OVRCameraRig 찾기
        OVRCameraRig rig = GetComponent<OVRCameraRig>();
        if (rig == null) rig = GetComponentInChildren<OVRCameraRig>();
        if (rig == null) rig = GetComponentInParent<OVRCameraRig>();
        if (rig == null) { Debug.LogError("DrumSticks: OVRCameraRig를 찾지 못함"); return; }

        leftTip = CreateStick("LeftStick", rig.leftControllerAnchor);
        rightTip = CreateStick("RightStick", rig.rightControllerAnchor);
    }

    Transform CreateStick(string stickName, Transform hand)
    {
        // 스틱 전체를 묶는 빈 오브젝트 (컨트롤러를 따라 움직임)
        Transform root = new GameObject(stickName).transform;
        root.SetParent(hand, false);
        root.localRotation = Quaternion.Euler(stickPitch, 0f, 0f);

        // 막대 부분 (원기둥)
        GameObject body = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        body.name = "Body";
        DestroyImmediate(body.GetComponent<Collider>()); // 충돌체 제거
        body.transform.SetParent(root, false);
        float total = stickLength + backLength;
        body.transform.localPosition = new Vector3(0f, 0f, (stickLength - backLength) / 2f);
        body.transform.localRotation = Quaternion.Euler(90f, 0f, 0f); // 세워진 원기둥을 앞쪽으로 눕힘
        body.transform.localScale = new Vector3(stickThickness, total / 2f, stickThickness);
        body.GetComponent<Renderer>().material.color = stickColor;

        // 스틱 끝 (공)
        GameObject tip = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        tip.name = "Tip";
        DestroyImmediate(tip.GetComponent<Collider>()); // 충돌체 제거
        tip.transform.SetParent(root, false);
        tip.transform.localPosition = new Vector3(0f, 0f, stickLength);
        tip.transform.localScale = Vector3.one * tipSize;
        tip.GetComponent<Renderer>().material.color = tipColor;

        return tip.transform;
    }
}