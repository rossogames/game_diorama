using Rossoforge.Scenes.Components;
using UnityEngine;

namespace Rossoforge.Core.SceneSystem.Demo
{
    [RequireComponent(typeof(Animator))]
    public class TransitionFadeInOut : SceneTransitionComponent
    {
        [HideInInspector] public Animator Animator;

        private void Awake()
        {
            Animator = GetComponent<Animator>();
        }

        public override void Close()
        {
            // In this example, we trigger the "Close" animation state in the Animator to initiate the transition effect.
            // You can customize this method to implement your own closing logic or animation triggers as needed.
            // At the end of the transition, you should call the OnTransitionInactive() method to signal that the transition is complete.
            Animator.SetTrigger("Close");
        }
    }
}