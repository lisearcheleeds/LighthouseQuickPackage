using Cysharp.Threading.Tasks;
using LighthouseExtends.InputLayer;
using LighthouseExtends.ScreenStack;
using VContainer;
using YourProduct.Input;

namespace YourProduct.View.Base
{
    public abstract class YourProductScreenStackBase : ScreenStackBase
    {
        IInputLayerController inputLayerController;
        InputActions inputActions;
        IInputLayer currentInputLayer;

        [Inject]
        public void Construct(IInputLayerController inputLayerController, InputActions inputActions)
        {
            this.inputLayerController = inputLayerController;
            this.inputActions = inputActions;
        }

        // Override to close the dialog with the Back action.
        protected virtual void OnBack()
        {
        }

        public override async UniTask OnEnter(bool isResume)
        {
            await base.OnEnter(isResume);

            currentInputLayer = new DefaultScreenStackInputLayer(inputActions, OnBack);

            // The priority 1 keeps it above the scene, which has 0, whichever is pushed later.
            inputLayerController.PushLayer(currentInputLayer, inputActions.Scene, 1);
        }

        public override async UniTask OnLeave()
        {
            // Still null when OnEnter has failed.
            if (currentInputLayer != null)
            {
                inputLayerController.PopLayer(currentInputLayer);
                currentInputLayer = null;
            }

            await base.OnLeave();
        }
    }
}
