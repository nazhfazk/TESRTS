using UnityEngine;
using System.Collections.Generic;

public class SelectionManager : MonoBehaviour
{
    public static SelectionManager Instance;

    public LayerMask unitLayer;
    public LayerMask groundLayer;

    private List<UnitController> selectedUnits = new List<UnitController>();

    void Awake()
    {
        if (Instance == null)
            Instance = this;
        else
            Destroy(gameObject);
    }

    void Update()
    {
        HandleSelection();
        HandleMovement();
    }

    void HandleSelection()
    {
        
        if (Input.GetMouseButtonDown(0))
        {
            Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
            RaycastHit hit;

            if (Physics.Raycast(ray, out hit, Mathf.Infinity, unitLayer))
            {
                UnitController unit = hit.collider.GetComponent<UnitController>();

                if (unit != null)
                {
                   
                    if (!Input.GetKey(KeyCode.LeftShift))
                    {
                        DeselectAll();
                    }

                    SelectUnit(unit);
                }
            }
            else
            {
               
                if (!Input.GetKey(KeyCode.LeftShift))
                    DeselectAll();
            }
        }
    }

    void HandleMovement()
    {
        // right click buat gerak
        if (Input.GetMouseButtonDown(1) && selectedUnits.Count > 0)
        {
            Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
            RaycastHit hit;

            if (Physics.Raycast(ray, out hit, Mathf.Infinity, groundLayer))
            {
                foreach (UnitController unit in selectedUnits)
                {
                    unit.MoveTo(hit.point);
                }
            }
        }
    }

    public void SelectUnit(UnitController unit)
    {
        if (!selectedUnits.Contains(unit))
        {
            selectedUnits.Add(unit);
            unit.SetSelected(true);
        }
    }

    public void DeselectUnit(UnitController unit)
    {
        if (selectedUnits.Contains(unit))
        {
            selectedUnits.Remove(unit);
            unit.SetSelected(false);
        }
    }

    public void DeselectAll()
    {
        foreach (UnitController unit in selectedUnits)
        {
            unit.SetSelected(false);
        }
        selectedUnits.Clear();
    }

    public List<UnitController> GetSelectedUnits()
    {
        return selectedUnits;
    }
}