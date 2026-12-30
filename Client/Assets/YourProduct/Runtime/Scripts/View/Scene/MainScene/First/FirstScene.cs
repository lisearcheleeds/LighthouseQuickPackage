using System.Threading;
using Cysharp.Threading.Tasks;
using Lighthouse.Scene;
using YourProduct.View.Base;
using YourProduct.LighthouseGenerated;
using VContainer;

namespace YourProduct.View.Scene.MainScene.First
{
    public class FirstScene : YourProductCanvasMainSceneBase<FirstScene.FirstTransitionData>
    {
        IFirstPresenter firstPresenter;

        public override MainSceneId MainSceneId => YourProductMainSceneId.First;

        public class FirstTransitionData : TransitionDataBase
        {
            public override MainSceneId MainSceneId => YourProductMainSceneId.First;
        }

        [Inject]
        public void Construct(IFirstPresenter firstPresenter)
        {
            this.firstPresenter = firstPresenter;
        }

        protected override async UniTask OnSetup()
        {
            await base.OnSetup();
            firstPresenter.Setup();
        }

        protected override async UniTask OnEnter(FirstTransitionData transitionData, ISceneTransitionContext context, CancellationToken cancelToken)
        {
            await base.OnEnter(transitionData, context, cancelToken);
            firstPresenter.OnEnter();
        }
    }
}
