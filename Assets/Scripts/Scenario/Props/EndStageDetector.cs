using NGarden.Main;

namespace NGarden.Scenario.Props
{
    public class EndStageDetector : Platform
    {
        private bool activated;

        protected override void StartCollisionAction()
        {
            if (activated)
            {
                return;
            }

            activated = true;
            GameController.Instance.StartEndStageSequence();
        }
    }
}