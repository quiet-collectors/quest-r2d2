using System.Collections.Generic;
using UnityEngine;

[ExecuteInEditMode]
public class StateMaster : MonoBehaviour
{
	public Dictionary<string, IState> _states;

	private string _current;

	private Stack<string> _stateStack;

	protected void Awake()
	{
		_current = string.Empty;
		Component[] componentsInChildren = GetComponentsInChildren(typeof(IState), includeInactive: true);
		_states = new Dictionary<string, IState>(componentsInChildren.Length);
		for (int i = 0; i < componentsInChildren.Length; i++)
		{
			IState state = componentsInChildren[i] as IState;
			_states.Add(state.Name, state);
			_states[state.Name].SetActive(active: false);
			_states[state.Name].SetStateManager(this);
		}
		_stateStack = new Stack<string>();
	}

	protected void Start()
	{
	}

	public void ChangeState(string sta)
	{
		if (_current != string.Empty)
		{
			_states[_current].LeaveState();
			_states[_current].SetActive(active: false);
		}
		if (!_states.ContainsKey(sta))
		{
			Debug.Log($"Key {sta} not contained.");
		}
		if (sta != string.Empty)
		{
			_states[sta].EnterState();
			_states[sta].SetActive(active: true);
		}
		_current = sta;
	}

	public void ChangeToNone()
	{
		if (_current != string.Empty)
		{
			_states[_current].SetActive(active: false);
		}
		_current = string.Empty;
	}

	public void PushState(string sta)
	{
		if (_current != string.Empty)
		{
			_stateStack.Push(_current);
		}
		ChangeState(sta);
	}

	public void PopScreen()
	{
		ChangeState(_stateStack.Pop());
	}

	public void ClearStack()
	{
		_stateStack.Clear();
	}

	public string GetState()
	{
		return _current;
	}
}
