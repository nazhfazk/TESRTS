using UnityEngine;
using UnityEngine.UI;

public class HealthBar : MonoBehaviour
{
    private GameObject barBackground;
    private GameObject barFill;

    void Start()
    {
        CreateSimpleHealthBar();
    }

    void CreateSimpleHealthBar()
    {
        
        barBackground = GameObject.CreatePrimitive(PrimitiveType.Quad);
        barBackground.transform.SetParent(transform);
        barBackground.transform.localPosition = new Vector3(0, 2.5f, 0);
        barBackground.transform.localScale = new Vector3(2, 0.2f, 1);
        barBackground.transform.localRotation = Quaternion.Euler(90, 0, 0);

        Renderer bgRenderer = barBackground.GetComponent<Renderer>();
        bgRenderer.material = new Material(Shader.Find("Unlit/Color"));
        bgRenderer.material.color = Color.red;

        Destroy(barBackground.GetComponent<Collider>());

        
        barFill = GameObject.CreatePrimitive(PrimitiveType.Quad);
        barFill.transform.SetParent(barBackground.transform);
        barFill.transform.localPosition = new Vector3(0, 0, -0.01f);
        barFill.transform.localScale = new Vector3(1, 1, 1);
        barFill.transform.localRotation = Quaternion.identity;

        Renderer fillRenderer = barFill.GetComponent<Renderer>();
        fillRenderer.material = new Material(Shader.Find("Unlit/Color"));
        fillRenderer.material.color = Color.green;

        Destroy(barFill.GetComponent<Collider>());
    }

    void Update()
    {

        if (barBackground != null)
        {
            barBackground.transform.LookAt(Camera.main.transform);
            barBackground.transform.Rotate(90, 0, 0);
        }
    }

    public void SetHealth(float current, float max)
    {
        if (barFill != null)
        {
            float percent = current / max;
            barFill.transform.localScale = new Vector3(percent, 1, 1);
            barFill.transform.localPosition = new Vector3((percent - 1) / 2, 0, -0.01f);
        }
    }
}