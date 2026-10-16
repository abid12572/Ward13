using System.Collections;
using UnityEngine;

public class HorrorEventTrigger : MonoBehaviour
{
    public Light targetLight;
    public AudioSource horrorAudio;
    public GameObject horrorFigure;

    public int flickerCount = 5;
    public float flickerDelay = 0.15f;

    private bool hasTriggered = false;

    private void OnTriggerEnter(Collider other)
    {
        if (hasTriggered)
            return;

        PlayerInventory player =
            other.GetComponent<PlayerInventory>();

        if (player != null)
        {
            hasTriggered = true;

            horrorAudio.Play();

            StartCoroutine(FlickerLight());

            Debug.Log("Horror event triggered.");
        }
    }

    private IEnumerator FlickerLight()
    {
        for (int i = 0; i < flickerCount; i++)
        {
            targetLight.enabled = false;
            yield return new WaitForSeconds(flickerDelay);

            targetLight.enabled = true;

            if (i == 2)
            {
                horrorFigure.SetActive(true);
            }

            yield return new WaitForSeconds(flickerDelay);

            if (i == 3)
            {
                horrorFigure.SetActive(false);
            }
        }

        horrorFigure.SetActive(false);
        targetLight.enabled = false;
    }
}