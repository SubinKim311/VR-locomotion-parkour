using UnityEngine;

// 1-3: 스틱 끝이 패드를 위에서 아래로 뚫고 지나가면 "쳤다"고 판정한다.
// 충돌체 없이 계산으로만 판정 (스틱이 코인을 먹으면 안 되니까).
public class DrumHits : MonoBehaviour
{
    [Header("치기 판정")]
    public float minHitSpeed = 1.2f;  // m/s. 이보다 느리게 내려오면 무시 (살짝 대기만 한 것)
    public float maxPlausibleSpeed = 20f; // m/s. 이보다 빠르면 추적 튐(순간이동)이라 무시
    public float rearmHeight = 0.03f; // 친 뒤 패드 위로 이만큼(m) 올라가야 다시 칠 수 있음
    public float edgeMargin = 0.03f;  // 패드 가장자리 여유 (m)

    [Header("이 속도(m/s) 이상이면 최대 세기")]
    public float maxHitSpeed = 9f;

    // 다음 단계에서 쓸 알림: (패드 번호 0=스네어 1=왼탐 2=오른탐 3=심벌, 왼손인지, 세기 0~1)
    public System.Action<int, bool, float> OnHit;

    DrumKit kit;
    DrumSticks sticks;
    Transform[] pads;
    Renderer[] padRenderers;
    float[] radii;
    Color[] baseColors;
    float[] flash = new float[4];
    Vector3[] prevTip = new Vector3[2];
    bool[] hasPrev = new bool[2];
    bool[,] armed = new bool[2, 4]; // [스틱, 패드] 지금 칠 수 있는 상태인지
    int lastRecenter = -1;

    void Start()
    {
        kit = GetComponent<DrumKit>();
        sticks = GetComponent<DrumSticks>();
    }

    // 패드와 스틱이 다 만들어진 뒤에 한 번만 준비
    bool Ready()
    {
        if (pads != null) return true;
        if (kit == null || sticks == null) return false;
        if (kit.snare == null || sticks.leftTip == null || sticks.rightTip == null) return false;

        pads = new Transform[] { kit.snare, kit.leftTom, kit.rightTom, kit.cymbal };
        radii = new float[] { kit.snareRadius, kit.tomRadius, kit.tomRadius, kit.cymbalRadius };
        padRenderers = new Renderer[4];
        baseColors = new Color[4];
        for (int p = 0; p < 4; p++)
        {
            padRenderers[p] = pads[p].GetComponent<Renderer>();
            baseColors[p] = padRenderers[p].material.color;
        }
        return true;
    }

    void Update()
    {
        if (!Ready()) return;

        // 드럼을 방금 다시 놓았으면 이번엔 판정 안 함 (패드가 순간이동하면서 가짜로 맞는 것 방지)
        if (kit.recenterCount != lastRecenter)
        {
            lastRecenter = kit.recenterCount;
            hasPrev[0] = false;
            hasPrev[1] = false;
        }

        Transform[] tips = { sticks.leftTip, sticks.rightTip };
        for (int s = 0; s < 2; s++)
        {
            // 플레이어 기준 좌표로 바꿔서 계산 (플레이어가 이동해도 영향 없음)
            Vector3 tip = transform.InverseTransformPoint(tips[s].position);
            if (hasPrev[s])
                for (int p = 0; p < 4; p++) CheckHit(s, p, prevTip[s], tip);
            prevTip[s] = tip;
            hasPrev[s] = true;
        }

        // 반짝임이 서서히 원래 색으로 돌아오게
        for (int p = 0; p < 4; p++)
        {
            if (flash[p] <= 0f) continue;
            flash[p] = Mathf.Max(0f, flash[p] - Time.deltaTime * 4f);
            padRenderers[p].material.color = Color.Lerp(baseColors[p], Color.white, flash[p]);
        }
    }

    void CheckHit(int s, int p, Vector3 before, Vector3 now)
    {
        // 패드 면이 향하는 방향 (플레이어 기준)
        Vector3 normal = transform.InverseTransformDirection(pads[p].up);
        // 판정 면 = 패드 윗면 + 스틱 끝 공의 반지름 (보이는 그대로 닿으면 맞게)
        Vector3 center = transform.InverseTransformPoint(pads[p].position) + normal * (pads[p].localScale.y + sticks.tipSize / 2f);

        // 패드 면으로부터의 높이 (+면 위, -면 아래)
        float hBefore = Vector3.Dot(before - center, normal);
        float hNow = Vector3.Dot(now - center, normal);

        // 충분히 위로 올라가면 다시 칠 수 있는 상태가 됨
        if (hNow > rearmHeight) armed[s, p] = true;

        // 위 -> 아래로 면을 통과했는지
        if (!armed[s, p] || hBefore <= 0f || hNow > 0f) return;

        // 통과한 지점이 패드 원 안쪽인지
        float t = hBefore / (hBefore - hNow);
        Vector3 crossPoint = Vector3.Lerp(before, now, t);
        Vector3 fromCenter = crossPoint - center;
        Vector3 sideways = fromCenter - normal * Vector3.Dot(fromCenter, normal);
        if (sideways.magnitude > radii[p] + edgeMargin) return;

        // 충분히 빠르게 내려왔는지
        float speed = (hBefore - hNow) / Time.deltaTime;
        if (speed < minHitSpeed) return;
        if (speed > maxPlausibleSpeed) return; // 사람이 낼 수 없는 속도 = 추적이 튄 것

        // 쳤다!
        armed[s, p] = false;
        // 세기: 최소 속도면 0, 최대 속도 이상이면 1
        float strength = Mathf.InverseLerp(minHitSpeed, maxHitSpeed, speed);
        flash[p] = 0.2f + 0.8f * strength; // 세게 칠수록 더 하얗게 (살살 치면 살짝만)
        Debug.Log($"HIT {pads[p].name} {(s == 0 ? "L" : "R")} speed={speed:F2} strength={strength:F2}");
        OnHit?.Invoke(p, s == 0, strength);
    }
}