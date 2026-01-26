using System.Collections.Generic;
using Project.Core.StateMachineModule;

namespace Project.Features.GameFlowModule
{
    public class GameFlowStateMachine : StateMachineBehaviour<StateBase> 
    {
        public GameFlowStateMachine(GlobalGameFlowState bootstrapGameFlowState,
                                    StartRoundFlowState startRoundFlowState,
                                    ReloadRoundFlowState reloadRoundFlowState) =>
            SetStates(new List<StateBase>() {
                bootstrapGameFlowState, 
                startRoundFlowState,
                reloadRoundFlowState
            });
    }
}