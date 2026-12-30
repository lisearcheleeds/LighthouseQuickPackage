using System;
using Cysharp.Threading.Tasks;
using Lighthouse.Scene;
using UnityEngine;
using VContainer;

namespace YourProduct.Core
{
    /// <summary>
    /// Use this instead of ISceneManager. A transition that fails leaves the scenes in an unknown state, so the app is rebooted.
    /// Requests that Lighthouse refuses, for example during another transition, are ignored.
    /// </summary>
    public sealed class YourProductSceneManager : IYourProductSceneManager
    {
        readonly ISceneManager sceneManager;
        readonly IApplicationLauncher applicationLauncher;

        public bool IsTransition => sceneManager.IsTransition;

        [Inject]
        public YourProductSceneManager(ISceneManager sceneManager, IApplicationLauncher applicationLauncher)
        {
            this.sceneManager = sceneManager;
            this.applicationLauncher = applicationLauncher;
        }

        UniTask IYourProductSceneManager.TransitionScene(
            TransitionDataBase nextTransitionData,
            TransitionType transitionType,
            MainSceneId backMainSceneId)
        {
            return Run(() => sceneManager.TransitionScene(nextTransitionData, transitionType, backMainSceneId));
        }

        UniTask IYourProductSceneManager.BackScene(TransitionType transitionType)
        {
            return Run(() => sceneManager.BackScene(transitionType));
        }

        async UniTask Run(Func<UniTask> transition)
        {
            try
            {
                await transition();
            }
            catch (LHSceneTransitionRefusedException e)
            {
                // Nothing has changed.
                Debug.LogWarning($"[YourProductSceneManager] The request was ignored. {e.Message}");
            }
            catch (Exception e) when (e is not OperationCanceledException)
            {
                Debug.LogError($"[YourProductSceneManager] Unhandled exception during a transition. Rebooting.\n{e}");

                // The calling scene is destroyed by the reboot, so do not wait for it here.
                applicationLauncher.Reboot().Forget();
            }
        }
    }
}
