using UnityEngine;

public class DisolveDriver : MonoBehaviour
{
    public const string k_PropertyName = "_Disolve_Amount";

    public Renderer targetRenderer;
    public int propertyId;

    public float duration = 1.5f;
    public bool pingpong = true;

    private float elapsed;

    private MaterialPropertyBlock block;

    private void Awake()
    {
        propertyId = Shader.PropertyToID(k_PropertyName);
        block = new();
    }

    private void Update()
    {
        elapsed += Time.deltaTime;
        float t = elapsed / duration;
        float amount = pingpong ? Mathf.PingPong(t, 1f) : Mathf.Clamp01(t);

        // targetRenderer.material.SetFloat(propertyId, amount); // 공유된 머티리얼이 아닌 인스턴싱 일어남, 안티 패턴
        targetRenderer.GetPropertyBlock(block);
        block.SetFloat(propertyId, amount);
        targetRenderer.SetPropertyBlock(block);
    }
}
