using UnityEngine;

public class InspectDocument : MonoBehaviour, IInteractable
{
    public InspectionManager inspectionManager;
    public Transform inspectionPoint;
    public string documentTitle;
    [TextArea(3, 10)]
    public string documentBody;

    public string GetInteractionText()
    {
        return "Press E to Read";
    }

    public void Interact()
    {
        if (inspectionManager == null || inspectionPoint == null)
            return;

        inspectionManager.SetDocumentContent(documentTitle, documentBody);
        inspectionManager.StartInspection(inspectionPoint);
    }
}