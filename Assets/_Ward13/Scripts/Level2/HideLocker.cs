using UnityEngine;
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
                if (enemy.IsChasing && enemy.Perception.CanSeePlayer) { WardProgress.Say("Not now, he can see me!"); return; }

            if (EnemyAttack.AnyBusyNear(view.position, 5f)) { WardProgress.Say("He is right here. Run first!"); return; }

            PlayerStealth.Current.IsHidden = true;
            WardUI.Instance.Hide(view, () => PlayerStealth.Current.IsHidden = false);
        }
    }
}
