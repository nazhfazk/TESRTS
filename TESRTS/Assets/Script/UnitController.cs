using UnityEngine;
using UnityEngine.AI;

public class UnitController : MonoBehaviour
{
    private NavMeshAgent agent;
    private bool isSelected = false;

    public GameObject selectionIndicator;

    void Start()
    {
        agent = GetComponent<NavMeshAgent>();

  
        if (selectionIndicator == null)
        {
            CreateSelectionIndicator();
        }

        selectionIndicator.SetActive(false);
    }

    void CreateSelectionIndicator()
    {
       
        GameObject ring = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        ring.transform.SetParent(transform);
        ring.transform.localPosition = new Vector3(0, 0.1f, 0);
        ring.transform.localScale = new Vector3(2f, 0.05f, 2f);

    
        Destroy(ring.GetComponent<Collider>());

     
        Renderer renderer = ring.GetComponent<Renderer>();
        renderer.material.color = Color.green;

        selectionIndicator = ring;
    }

    public void SetSelected(bool selected)
    {
        isSelected = selected;

        if (selectionIndicator != null)
            selectionIndicator.SetActive(selected);
    }

    public void MoveTo(Vector3 destination)
    {
        if (agent != null && agent.isOnNavMesh)
        {
            agent.SetDestination(destination);
        }
    }

    public bool IsSelected()
    {
        return isSelected;
    }
}