using UnityEngine;
using Ward13.Sound;
using Ward13.AI;
using Ward13.Story;

namespace Ward13.Level2
{
    /// <summary>
    /// Press E to hide inside. Enemies cannot see or catch a hidden player,
    /// but it does not work while a chasing enemy is looking at you.
    /// </summary>
    public class HideLocker : MonoBehaviour, IStoryInteractable
    {
        public Transform view;              // the camera looks out through the door

        public void Interact()
        {
            foreach (EnemyAI enemy in EnemyAI.Active)
                if (enemy.IsChasing && enemy.Perception.CanSeePlayer) { WardProgress.Say("Abhi nahi, woh mujhe dekh raha hai!"); return; }

            if (EnemyAttack.AnyBusyNear(view.position, 5f)) { WardProgress.Say("Woh bilkul saamne hai! Pehle bhaago!"); return; }

            PlayerStealth.Current.IsHidden = true;
            Sfx.Play("locker_open", 0.7f);
            WardUI.Instance.Hide(view, () => { PlayerStealth.Current.IsHidden = false; Sfx.Play("locker_close", 0.6f); });
        }
    }
}
