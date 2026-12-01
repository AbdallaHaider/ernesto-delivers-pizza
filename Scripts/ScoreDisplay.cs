using Godot;
using System;

public partial class ScoreDisplay : Label
{
	[Export] public float DropStepTime = 0.04f;
	[Export] public float MaxDropDuration = 1.0f;

	private int _currentScore;
	private int _displayedMult;
	private int _targetMult;

	private int _dropStartMult;
	private float _dropElapsed;
	private float _dropDuration;
	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
		_currentScore = ScoreManager.Instance.CurrentScore;
		_displayedMult = ScoreManager.Instance.CurrentMultiplier;
		_targetMult = _displayedMult;

		UpdateText();
        ScoreManager.Instance.ScoreChanged += OnScoreChanged;
	}

	private void OnScoreChanged(int newScore, int newMult)
    {
		_currentScore = newScore;

		if (newMult < _targetMult)
		{
			_dropStartMult = _displayedMult;
			_targetMult = newMult;
			_dropElapsed = 0f;

			int totalSteps = _dropStartMult - _targetMult;
			_dropDuration = Mathf.Min(totalSteps * DropStepTime, MaxDropDuration);

			if (_dropDuration <= 0f)
			{
				_displayedMult = _targetMult;
			}
		}
		else if (newMult > _targetMult)
		{
			// Multiplier increased: snap immediately and cancel any active drop
			_targetMult = newMult;
			_displayedMult = newMult;
			_dropDuration = 0f;
		}

		UpdateText();
    }

	public override void _ExitTree()
    {
        // Always unsubscribe from global signals when the node is destroyed to prevent errors
        if (ScoreManager.Instance != null)
        {
            ScoreManager.Instance.ScoreChanged -= OnScoreChanged;
        }
	}
	public override void _Process(double delta)
	{
		if (_displayedMult <= _targetMult) return;

		_dropElapsed += (float)delta;
		float progress = Mathf.Clamp(_dropElapsed / _dropDuration, 0f, 1f);

		int nextMult = (progress >= 1f)
			? _targetMult
			: Mathf.Max(_targetMult, Mathf.FloorToInt(Mathf.Lerp(_dropStartMult, _targetMult, progress)));

		if (nextMult != _displayedMult)
		{
			_displayedMult = nextMult;
			UpdateText();
	}
	}

	private void UpdateText()
	{
		Text = $"Score:{_currentScore} Mult:{_displayedMult}x";
	}
}
