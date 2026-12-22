using UnityEngine;
using Ward13.Story;

namespace Ward13.Level2
{
    /// <summary>Puzzle 4: the old generator needs a few pulls to start. Every pull can be heard far away.</summary>
    public class GeneratorSwitch : MonoBehaviour, IStoryInteractable
    {
        public int pullsNeeded = 3;
        public float noiseRadius = 35f;     // metres
        public Renderer statusLight;
        public Material greenLight;
        public Light[] exitLights;          // white lights that show the way out

        int pulls;

        void Start()
        {
            foreach (Light l in exitLights) l.enabled = false;
        }

        public void Interact()
        {
            if (WardProgress.Instance.GeneratorOn) { WardProgress.Say("The generator is running."); return; }

            pulls++;
            WardProgress.MakeNoise(transform.position, noiseRadius);
            if (pulls < pullsNeeded) { WardProgress.Say(pulls == 1 ? "It coughs... He must have heard that. Again!" : "Almost. Again!"); return; }

            statusLight.sharedMaterial = greenLight;
            foreach (Light l in exitLights) l.enabled = true;
            WardProgress.Instance.StartedGenerator();
            WardProgress.Say("It runs. The emergency exit has power.");
        }
    }
}
