using UnityEngine;

/// <summary>
/// 카메라를 회전시켜 UV 패닝(머티리얼 스크롤)이 카메라 회전과
/// 독립적으로 동작하는지 테스트하기 위한 스크립트.
/// Camera 오브젝트에 부착하세요.
///
/// 참고: 머티리얼 Scroll Speed 는 UV/초, 회전은 도/초 라 단위가 다릅니다.
///       "같은 속도"는 정해진 환산이 없으므로 degreesPerSecond 를
///       조절하며 시각적으로 맞춰 비교하면 됩니다.
/// </summary>
public class CameraScrollTest : MonoBehaviour
{
    public enum Mode
    {
        RotateInPlace, // 제자리에서 방향만 회전 (오브젝트가 화면 밖으로 빠르게 벗어날 수 있음)
        OrbitTarget    // 타깃을 중심으로 공전하며 계속 바라봄 (오브젝트가 프레임에 유지됨)
    }

    [Header("모드")]
    public Mode mode = Mode.OrbitTarget;

    [Header("회전 속도")]
    [Tooltip("초당 회전 각도(도). 머티리얼 Scroll Speed(UV/초)와 단위가 다르므로 시각적으로 맞춰 조정")]
    public float degreesPerSecond = 10f;

    [Tooltip("회전 축 (Y=yaw, 머티리얼의 X 스크롤과 화면상 좌우로 대응)")]
    public Vector3 axis = Vector3.up;

    [Header("OrbitTarget 모드 전용")]
    [Tooltip("공전 중심 (보통 머티리얼이 붙은 오브젝트). 비우면 월드 원점 사용")]
    public Transform target;

    void Update()
    {
        float delta = degreesPerSecond * Time.deltaTime;

        if (mode == Mode.RotateInPlace)
        {
            // 카메라 위치는 그대로, 방향(orientation)만 회전
            transform.Rotate(axis.normalized, delta, Space.World);
        }
        else
        {
            // 타깃을 중심으로 공전 + 계속 바라보기 → 텍스처 흐름을 안정적으로 관찰 가능
            Vector3 pivot = target ? target.position : Vector3.zero;
            transform.RotateAround(pivot, axis.normalized, delta);
            transform.LookAt(pivot);
        }
    }
}
