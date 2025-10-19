//--  Includes  --//
using UnityEngine;

//--  Local  --//





namespace Pinball.Controllers
{

	[RequireComponent(typeof(HingeJoint))]
	[RequireComponent(typeof(AudioSource))]
	public class Paddle : MonoBehaviour
	{
		private HingeJoint _hingeJoint;
		private JointMotor _jointMotor = new();

		private AudioSource _audioSource;

		public KeyCode key = KeyCode.LeftArrow; // assign Left/Right
		public float hitStrength;
		public float flipperSpeed;

		private bool _isFlipped = false;


		//----------------------------------------------------------------------------------------------------------------------------//


		private void Awake()
		{
			_hingeJoint = GetComponent<HingeJoint>();
			_audioSource = GetComponent<AudioSource>();

			_jointMotor = _hingeJoint.motor;
			_jointMotor.force = hitStrength;
		}


		private void Update()
		{
			if (Input.GetKey(key))
			{
				if (!_isFlipped) _audioSource.Play();
				_isFlipped = true;


				_jointMotor.targetVelocity = flipperSpeed;   // flip upward
			}
			else
			{
				if (_isFlipped) _audioSource.Play();
				_isFlipped = false;
				_jointMotor.targetVelocity = -flipperSpeed;  // return to rest
			}

			_hingeJoint.motor = _jointMotor;
		}
	}
}