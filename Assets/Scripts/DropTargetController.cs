//--  Includes  --//
using System.Collections;
using UnityEngine;

//--  Local  --//





public class DropTargetController : MonoBehaviour
{

	private int _acitveTargets = 4;



	//----------------------------------------------------------------------------------------------------------------------------//



	private void OnEnable()
	{
		EventBus.Register(EventType.OnStartGame, () => _acitveTargets = 4);
		EventBus.Register(EventType.DropTargetHit, OnDropTargetHit);
	}
	private void OnDisable() => EventBus.Unregister(EventType.DropTargetHit, OnDropTargetHit);





	private void OnDropTargetHit()
	{
		_acitveTargets--;

		if (_acitveTargets <= 0)
		{
			_acitveTargets = 4;

			StartCoroutine(ResetTargets());
		}
	}

	private IEnumerator ResetTargets()
	{
		yield return new WaitForSeconds(1f);

		_acitveTargets = 4;
		FindAnyObjectByType<GameManager>().AddPoints(500);
		EventBus.Raise(EventType.ResetDropTargets);
	}


}
