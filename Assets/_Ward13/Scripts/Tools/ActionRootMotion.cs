using UnityEngine;

namespace Ward13.Tools
{
    /// <summary>
    /// Test-only: sits on the Animator object. Locomotion clips are in place (root motion ignored); while a
    /// pick-up / open-door action plays, the clip's own step is passed to the TestCharacterMover's controller.
    /// </summary>
    [RequireComponent(typeof(Animator))]
    public class ActionRootMotion : MonoBehaviour
    {
        Animator _anim;
        TestCharacterMover _mover;

        void Awake()
        {
            _anim = GetComponent<Animator>();
            _mover = GetComponentInParent<TestCharacterMover>();
        }

        void OnAnimatorMove()
        {
            if (_mover != null && _anim != null) _mover.ApplyActionMotion(_anim.deltaPosition);
        }
    }
}
