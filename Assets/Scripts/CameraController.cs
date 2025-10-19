//--  Includes  --//
using System.Collections;
using Unity.Cinemachine;
using UnityEngine;

//--  Local  --//





public class CameraController : MonoBehaviour
{


	[SerializeField] private CinemachineCamera _mainView;
	[SerializeField] private CinemachineCamera _ballView;
	[SerializeField] private CinemachineCamera _remainingView;


	//----------------------------------------------------------------------------------------------------------------------------//



	private void Start()
	{
		_mainView.gameObject.SetActive(true);
		_ballView.gameObject.SetActive(false);
	}



	private void OnEnable()
	{
		EventBus.Register(EventType.OnStartGame, NewBall);
		EventBus.Register(EventType.OnLoseBall, NewBall);
	}

	private void OnDisable()
	{
		EventBus.Unregister(EventType.OnLoseBall, NewBall);
		EventBus.Unregister(EventType.OnStartGame, NewBall);
	}


	private void NewBall() => StartCoroutine(SwitchView());


	private IEnumerator SwitchView()
	{
		_mainView.gameObject.SetActive(false);
		_remainingView.gameObject.SetActive(true);
		yield return new WaitForSeconds(2.5f);

		_remainingView.gameObject.SetActive(false);
		_ballView.gameObject.SetActive(true);
		yield return new WaitForSeconds(2f);

		_mainView.gameObject.SetActive(true);
		_ballView.gameObject.SetActive(false);
	}


}
