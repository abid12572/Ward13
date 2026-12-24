using UnityEngine;
using Ward13.Sound;

namespace Ward13.Level2
{
    /// <summary>
    /// Puzzle 5: four breakers in the Electrical Control room that must be switched on in the right order.
    /// The order is on the note next to them. A right one turns green, a wrong one switches all of them off again.
    /// </summary>
    public class BreakerPanel : MonoBehaviour
    {
        public int[] order = { 3, 1, 2, 4 };   // breaker numbers, first to last
        public int helpAfter = 3;              // wrong tries before Adam says the order
        public Renderer[] lights;              // breaker 1 to 4
        public Material greenLight, redLight;
        public float noiseRadius = 12f;        // metres, only a wrong one is loud

        int done, wrong;

        void Start() => AllOff();

        public void Switch(int index)
        {
            WardProgress progress = WardProgress.Instance;
            if (progress.BreakersOn) { WardProgress.Say("Charon breaker on hain."); return; }
            if (!progress.PowerOn) { WardProgress.Say("Breaker mein power nahi hai."); return; }

            int number = index + 1;
            Sfx.At("breaker_switch", lights[index].transform.position);
            for (int i = 0; i < done; i++)
                if (order[i] == number) { WardProgress.Say($"Breaker {number} pehle se on hai."); return; }

            if (number != order[done])
            {
                AllOff();
                wrong++;
                Sfx.At("short_circuit", transform.position);
                WardProgress.MakeNoise(transform.position, noiseRadius);
                if (wrong >= helpAfter) AdamGuide.Speak($"Tarteeb yeh hai: {string.Join(", phir ", order)}.", 7f);
                else WardProgress.Say("Ghalat tarteeb! Sab band ho gaye. Saath wala note parho, phir shuru se.");
                return;
            }

            lights[index].sharedMaterial = greenLight;
            done++;
            if (done < order.Length) { WardProgress.Say($"Sahi! {done}/{order.Length} on."); return; }
            progress.SetBreakers();
            WardProgress.Say("Charon green! Ab generator chal sakta hai.");
        }

        void AllOff()
        {
            done = 0;
            foreach (Renderer light in lights) light.sharedMaterial = redLight;
        }
    }
}
