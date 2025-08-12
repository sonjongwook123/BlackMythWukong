namespace Player
{
    public interface IState
    {
        void EnterState(); // 상태에 진입할 때 호출
        void UpdateState(); // 매 프레임마다 호출
        void ExitState(); // 상태에서 나갈 때 호출
    }
}