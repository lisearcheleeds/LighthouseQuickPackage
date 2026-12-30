using VContainer;

namespace YourProduct.View.Scene.MainScene.First
{
    public sealed class FirstPresenter : IFirstPresenter
    {
        IFirstView firstView;

        [Inject]
        public void Construct(IFirstView firstView)
        {
            this.firstView = firstView;
        }

        void IFirstPresenter.Setup()
        {
        }

        void IFirstPresenter.OnEnter()
        {
        }
    }
}
