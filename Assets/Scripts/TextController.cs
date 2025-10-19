//--  Includes  --//
using System.Collections;
using TMPro;
using UnityEngine;

//--  Local  --//





public class TextController : MonoBehaviour
{

	[SerializeField] private GameObject _startPanel;
	[SerializeField] private GameObject _gameOverPanel;

	[SerializeField] private TMP_Text _pointsText;
	[SerializeField] private TMP_Text _highScoreText;

	[SerializeField] private TMP_Text _livesText;

	private int _points = 0;
	private int _lives = 3;
	private int _highScore = 0;


	//----------------------------------------------------------------------------------------------------------------------------//




	private void Start()
	{
		_highScoreText.text = "Highscore: " + _highScore.ToString();
		_gameOverPanel.SetActive(false);
	}


	private void OnEnable()
	{
		EventBus.Register(EventType.OnStartGame, Reset);
		EventBus.Register<int>(EventType.OnUpdatePoints, UpdatePoints);
		EventBus.Register(EventType.OnLoseBall, BeginUpdateLives);
		EventBus.Register(EventType.OnLoseGame, UpdateHighScore);
	}

	private void OnDisable()
	{
		EventBus.Unregister(EventType.OnStartGame, Reset);
		EventBus.Unregister<int>(EventType.OnUpdatePoints, UpdatePoints);
		EventBus.Unregister(EventType.OnLoseBall, BeginUpdateLives);
	}



	public void BeginUpdateLives() => StartCoroutine(UpdateLives());


	public void StartGame()
	{
		_gameOverPanel.SetActive(false);
		_startPanel.SetActive(false);
		EventBus.Raise(EventType.OnStartGame);
	}



	private IEnumerator UpdateLives()
	{
		yield return new WaitForSeconds(1.5f);


		_lives--;
		_livesText.text = _lives.ToString();
	}


	public void UpdatePoints(int pointAmount)
	{
		_points = pointAmount;
		_pointsText.text = "Current Points: " + pointAmount.ToString();
	}



	private void UpdateHighScore()
	{
		if (_highScore >= _points) return;
		_highScore = _points;
		_highScoreText.text = "Highscore: " + _points.ToString();

		_gameOverPanel.SetActive(true);
	}


	private void Reset()
	{
		_pointsText.text = "0";
		_livesText.text = "3";
		_lives = 3;
	}


}
