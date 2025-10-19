//--  Includes  --//
using UnityEngine;
using Unity;
using Unity.Cinemachine;
using System.Collections;

//--  Local  --//





public class GameManager : MonoBehaviour
{

	private int _lives = 3;

	private int _currentPoints = 0;
	private int _multiplier = 1;



	//----------------------------------------------------------------------------------------------------------------------------//


	private void OnEnable()
	{
		EventBus.Register(EventType.OnUpdateMultiplier, IncreaseMultiplier);
		EventBus.Register(EventType.OnStartGame, Reset);
	}

	private void OnDisable()
	{
		EventBus.Unregister(EventType.OnUpdateMultiplier, IncreaseMultiplier);
		EventBus.Unregister(EventType.OnStartGame, Reset);
	}


	private void Reset()
	{
		_lives = 3;
		_currentPoints = 0;
		_multiplier = 1;
	}



	public void LoseBall()
	{
		if (_lives <= 0) EventBus.Raise(EventType.OnLoseGame);
		else
		{
			_multiplier = 1;

			_lives--;

			EventBus.Raise(EventType.OnLoseBall);
		}
	}




	public void IncreaseMultiplier() => _multiplier++;



	public void AddPoints(int pointAmount)
	{
		_currentPoints += pointAmount * _multiplier;

		EventBus.Raise<int>(EventType.OnUpdatePoints, _currentPoints);
	}

}
