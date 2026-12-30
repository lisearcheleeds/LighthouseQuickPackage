using System.Threading;
using Cysharp.Threading.Tasks;
using Lighthouse.Scene;
using Lighthouse.Scene.SceneBase;
using LighthouseExtends.Addressable;
using LighthouseExtends.Animation;
using LighthouseExtends.InputLayer;
using UnityEngine;
using UnityEngine.InputSystem;
using VContainer;
using YourProduct.Core;
using YourProduct.Input;

namespace YourProduct.View.Base
{
    [RequireComponent(typeof(LHSceneTransitionAnimatorManager))]
    public abstract class YourProductCanvasMainSceneBase<TTransitionData> : CanvasMainSceneBase<TTransitionData>
        where TTransitionData : TransitionDataBase
    {
        #region Addressable

        IAssetManager assetManager;

        // What a scene loads through this scope is released when the scene is unloaded.
        protected IAssetScope AssetScope { get; private set; }

        [Inject]
        public void Construct(IAssetManager assetManager)
        {
            this.assetManager = assetManager;
        }

        protected override async UniTask OnSetup()
        {
            await base.OnSetup();
            AssetScope = assetManager.CreateScope();
        }

        public override async UniTask OnUnload()
        {
            await base.OnUnload();
            AssetScope?.Dispose();
            AssetScope = null;
        }

        #endregion

        #region Animation

        [SerializeField] LHSceneTransitionAnimatorManager sceneTransitionAnimatorManager;

#if UNITY_EDITOR
        void Reset()
        {
            sceneTransitionAnimatorManager = GetComponent<LHSceneTransitionAnimatorManager>();
        }
#endif

        public override void ResetInAnimation(ISceneTransitionContext context)
        {
            sceneTransitionAnimatorManager.ResetInAnimation();
        }

        protected override UniTask InAnimation(ISceneTransitionContext context)
        {
            return sceneTransitionAnimatorManager.InAnimation();
        }

        protected override UniTask OutAnimation(ISceneTransitionContext context)
        {
            return sceneTransitionAnimatorManager.OutAnimation();
        }

        #endregion

        #region InputLayer

        IYourProductSceneManager sceneManager;
        IInputLayerController inputLayerController;
        InputActions inputActions;
        IInputLayer currentInputLayer;

        [Inject]
        public void Construct(IYourProductSceneManager sceneManager, IInputLayerController inputLayerController, InputActions inputActions)
        {
            this.sceneManager = sceneManager;
            this.inputLayerController = inputLayerController;
            this.inputActions = inputActions;
        }

        // Override to give a scene its own input layer (return null for no input layer)
        protected virtual IInputLayer CreateInputLayer(InputActions inputActions)
        {
            return new DefaultSceneInputLayer(inputActions, OnBack);
        }

        protected virtual InputActionMap GetInputLayerActionMap(InputActions inputActions)
        {
            return inputActions.Scene;
        }

        // Not called during a transition: ProductLifetimeScope registers the input layers so that they stop while the input is blocked.
        protected virtual void OnBack()
        {
            sceneManager.BackScene().Forget();
        }

        protected override async UniTask OnEnter(ISceneTransitionContext context, CancellationToken cancelToken)
        {
            currentInputLayer = CreateInputLayer(inputActions);
            if (currentInputLayer != null)
            {
                inputLayerController.PushLayer(currentInputLayer, GetInputLayerActionMap(inputActions));
            }

            await base.OnEnter(context, cancelToken);
        }

        protected override async UniTask OnLeave(ISceneTransitionContext context, CancellationToken cancelToken)
        {
            await base.OnLeave(context, cancelToken);

            if (currentInputLayer != null)
            {
                inputLayerController.PopLayer(currentInputLayer);
                currentInputLayer = null;
            }
        }

        #endregion
    }
}
