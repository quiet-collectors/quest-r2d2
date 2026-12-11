public interface IState
{
	string Name { get; }

	void SetActive(bool active);

	void SetStateManager(StateMaster sm);

	void EnterState();

	void LeaveState();

	void HeavyUpdate();
}
