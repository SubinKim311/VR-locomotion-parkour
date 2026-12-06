using UnityEngine;

// 드럼 세트를 만들고, 플레이어 앞에 배치하는 스크립트
public class DrumKit : MonoBehaviour
{
    [Header("머리(카메라) - 비워두면 자동으로 찾음")]
    public Transform hmd;

    [Header("패드 위치 (머리 기준, 단위: m)  x=오른쪽, y=위, z=앞")]
    public Vector3 snareOffset    = new Vector3( 0.00f, -0.55f, 0.60f);
    public Vector3 leftTomOffset  = new Vector3(-0.45f, -0.45f, 0.45f);
    public Vector3 rightTomOffset = new Vector3( 0.45f, -0.45f, 0.45f);
    public Vector3 cymbalOffset   = new Vector3( 0.30f,  0.20f, 0.55f);

    [Header("패드 크기 (반지름, m)")]
    public float snareRadius  = 0.18f;
    public float tomRadius    = 0.15f;
    public float cymbalRadius = 0.20f;

    [Header("패드가 플레이어 쪽으로 기울어진 각도")]
    public float drumTilt   = 15f;
    public float cymbalTilt = 35f;

    // 다른 단계에서 쓸 수 있도록 패드를 저장해둠
    [HideInInspector] public Transform kitRoot;
    [HideInInspector] public Transform snare, leftTom, rightTom, cymbal;
    [HideInInspector] public int recenterCount; // 드럼을 다시 놓은 횟수 (치기 판정이 순간이동을 무시하는 데 씀)

    void Start()
    {
        // 머리를 안 넣었으면 기존 이동 스크립트에서 가져오기
        if (hmd == null)
        {
            LocomotionTechnique loco = GetComponent<LocomotionTechnique>();
            if (loco != null && loco.hmd != null) hmd = loco.hmd.transform;
        }

        // 드럼 세트 전체를 담을 빈 오브젝트 (플레이어의 자식으로)
        kitRoot = new GameObject("DrumKit").transform;
        kitRoot.SetParent(transform, false);

        // 패드 4개 만들기
        snare    = CreatePad("Snare",    snareOffset,    snareRadius,  new Color(0.45f, 0.45f, 0.5f), drumTilt,   0.04f);
        leftTom  = CreatePad("LeftTom",  leftTomOffset,  tomRadius,    new Color(0.2f, 0.5f, 1.0f), drumTilt,   0.05f);
        rightTom = CreatePad("RightTom", rightTomOffset, tomRadius,    new Color(1.0f, 0.4f, 0.2f), drumTilt,   0.05f);
        cymbal   = CreatePad("Cymbal",   cymbalOffset,   cymbalRadius, new Color(1.0f, 0.8f, 0.2f), cymbalTilt, 0.01f);

        // 헤드셋 위치가 안정될 때까지 0.5초 기다렸다가 드럼을 내 앞에 놓기
        Invoke(nameof(Recenter), 0.5f);

        // 헤드셋을 머리에 쓰는 순간 드럼을 다시 내 앞에 놓기
        OVRManager.HMDMounted += RecenterSoon;
    }

    void RecenterSoon()
    {
        Invoke(nameof(Recenter), 0.5f);
    }

    void OnDestroy()
    {
        OVRManager.HMDMounted -= RecenterSoon;
    }

    void Update()
    {
        // A 버튼(오른손) 또는 X 버튼(왼손)을 누르면 드럼을 다시 내 앞으로
        if (OVRInput.GetDown(OVRInput.Button.One) || OVRInput.GetDown(OVRInput.Button.Three))
        {
            Recenter();
        }
    }

    // 드럼 세트를 지금 머리 위치와 바라보는 방향에 맞춰 놓기
    public void Recenter()
    {
        if (hmd == null) return;

        Vector3 headLocal = transform.InverseTransformPoint(hmd.position);
        Vector3 forwardLocal = transform.InverseTransformDirection(hmd.forward);
        forwardLocal.y = 0f;                       // 위아래 기울기는 무시 (수평 방향만)
        if (forwardLocal.sqrMagnitude < 0.0001f) forwardLocal = Vector3.forward;

        kitRoot.localPosition = headLocal;
        kitRoot.localRotation = Quaternion.LookRotation(forwardLocal.normalized, Vector3.up);
        recenterCount++;
    }

    // 원기둥 모양 패드 하나 만들기
    Transform CreatePad(string padName, Vector3 offset, float radius, Color color, float tilt, float thickness)
    {
        GameObject pad = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        pad.name = padName;

        // 중요! Collider를 바로 지운다.
        // 플레이어 아래에 Collider가 있으면 패드가 코인을 먹어버려서 규칙 위반이 됨
        DestroyImmediate(pad.GetComponent<Collider>());

        pad.transform.SetParent(kitRoot, false);
        pad.transform.localPosition = offset;

        // 윗면이 플레이어 쪽을 살짝 향하도록 기울이기
        Vector3 toPlayer = -offset;
        toPlayer.y = 0f;
        Vector3 padUp = Vector3.RotateTowards(Vector3.up, toPlayer.normalized, tilt * Mathf.Deg2Rad, 0f);
        pad.transform.localRotation = Quaternion.FromToRotation(Vector3.up, padUp);

        // Unity 원기둥은 기본 지름 1, 높이 2 → 원하는 크기로 줄이기
        pad.transform.localScale = new Vector3(radius * 2f, thickness / 2f, radius * 2f);

        pad.GetComponent<Renderer>().material.color = color;
        return pad.transform;
    }
}