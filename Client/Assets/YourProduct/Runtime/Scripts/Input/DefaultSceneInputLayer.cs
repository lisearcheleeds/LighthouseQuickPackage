using System;
using LighthouseExtends.InputLayer;
using UnityEngine.InputSystem;

namespace YourProduct.Input
{
    public class DefaultSceneInputLayer : IInputLayer
    {
        readonly InputAction backAction;
        readonly Action onBack;

        public DefaultSceneInputLayer(InputActions inputActions, Action onBack)
        {
            backAction = inputActions.Scene.Back;
            this.onBack = onBack;
        }

        public virtual bool BlocksAllInput => false;

        public virtual bool OnActionStarted(InputAction.CallbackContext context)
        {
            return false;
        }

        public virtual bool OnActionPerformed(InputAction.CallbackContext context)
        {
            if (context.action != backAction)
            {
                return false;
            }

            onBack();
            return true;
        }

        public virtual bool OnActionCanceled(InputAction.CallbackContext context)
        {
            return false;
        }
    }
}
