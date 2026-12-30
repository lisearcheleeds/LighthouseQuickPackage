using System;

namespace YourProduct.Input
{
    public class DefaultScreenStackInputLayer : DefaultSceneInputLayer
    {
        public DefaultScreenStackInputLayer(InputActions inputActions, Action onBack) : base(inputActions, onBack)
        {
        }

        // The scene behind the dialog receives no input.
        public override bool BlocksAllInput => true;
    }
}
