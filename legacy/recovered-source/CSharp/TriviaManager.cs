using System;
using System.Collections.Generic;
using System.IO;
using System.Xml;
using UnityEngine;

public class TriviaManager : MonoBehaviour
{
	public Color defaultColor;

	public Color overColor;

	public Color correctColor;

	public Color incorrectColor;

	public Color defaultColorGlow;

	public Color overColorGlow;

	public Color correctColorGlow;

	public Color incorrectColorGlow;

	public float durationBetweenQuestions = 2f;

	private bool hotspotsEnabled;

	private static List<string> _questions;

	private static List<List<string>> _answers;

	private static List<string> _correctAnswers;

	private WWW _strWWW;

	private GuiLabel _currentQuestion;

	private GuiLabel[] _currentAnswers;

	private GuiTexture[] _currentGlows;

	private string _configFile;

	public AudioClip mouseOver;

	public AudioClip triviaRight;

	public AudioClip triviaWrong;

	private void Awake()
	{
		_currentAnswers = new GuiLabel[3];
		_currentGlows = new GuiTexture[3];
		_questions = new List<string>();
		_answers = new List<List<string>>();
		_correctAnswers = new List<string>();
	}

	public void StartTrivia()
	{
		base.gameObject.SetActiveRecursively(state: true);
		Component[] componentsInChildren = GetComponentsInChildren(typeof(GuiLabel));
		int num = componentsInChildren.Length;
		for (int i = 0; i < num; i++)
		{
			GuiLabel guiLabel = (GuiLabel)componentsInChildren[i];
			if (guiLabel.name == "Question")
			{
				_currentQuestion = guiLabel;
			}
			else if (guiLabel.name == "AnswerA")
			{
				_currentAnswers[0] = guiLabel;
				_currentAnswers[0].MouseEvent += FirstAnswerButtonHandle;
				_currentAnswers[0].color = defaultColor;
				_currentAnswers[0].MouseEnabled = true;
			}
			else if (guiLabel.name == "AnswerB")
			{
				_currentAnswers[1] = guiLabel;
				_currentAnswers[1].MouseEvent += SecondAnswerButtonHandle;
				_currentAnswers[1].color = defaultColor;
				_currentAnswers[1].MouseEnabled = true;
			}
			else if (guiLabel.name == "AnswerC")
			{
				_currentAnswers[2] = guiLabel;
				_currentAnswers[2].MouseEvent += ThirdAnswerButtonHandle;
				_currentAnswers[2].color = defaultColor;
				_currentAnswers[2].MouseEnabled = true;
			}
		}
		Component[] componentsInChildren2 = GetComponentsInChildren(typeof(GuiTexture));
		int num2 = componentsInChildren2.Length;
		for (int j = 0; j < num2; j++)
		{
			GuiTexture guiTexture = (GuiTexture)componentsInChildren2[j];
			if (guiTexture.name == "GlowA")
			{
				_currentGlows[0] = guiTexture;
				_currentGlows[0].color = defaultColorGlow;
			}
			else if (guiTexture.name == "GlowB")
			{
				_currentGlows[1] = guiTexture;
				_currentGlows[1].color = defaultColorGlow;
			}
			else if (guiTexture.name == "GlowC")
			{
				_currentGlows[2] = guiTexture;
				_currentGlows[2].color = defaultColorGlow;
			}
		}
		hotspotsEnabled = true;
		SetNextQuestion();
	}

	public bool Parse()
	{
		MemoryStream memoryStream = null;
		try
		{
			memoryStream = new MemoryStream(_strWWW.bytes);
		}
		catch (Exception ex)
		{
			Debug.Log($"Error trying to get _strWWW.bytes for the trivia. ({ex.Message})");
			return false;
		}
		XmlTextReader xmlTextReader = new XmlTextReader(memoryStream);
		List<string> list = new List<string>();
		while (xmlTextReader.Read())
		{
			string text = xmlTextReader.Name;
			switch (xmlTextReader.NodeType)
			{
			case XmlNodeType.Element:
			{
				string text2 = text;
				if (text2 == null)
				{
					break;
				}
				text2 = string.IsInterned(text2);
				if ((object)text2 == "question")
				{
					if (xmlTextReader.HasAttributes)
					{
						xmlTextReader.MoveToAttribute(0);
						_questions.Add(xmlTextReader.Value);
						xmlTextReader.MoveToAttribute(1);
						_correctAnswers.Add(xmlTextReader.Value);
					}
					list = new List<string>();
				}
				else if ((object)text2 == "answer" && xmlTextReader.HasAttributes)
				{
					for (int i = 0; i < xmlTextReader.AttributeCount; i++)
					{
						xmlTextReader.MoveToAttribute(i);
						list.Add(xmlTextReader.Value);
					}
				}
				break;
			}
			case XmlNodeType.EndElement:
				if (text == "question")
				{
					_answers.Add(list);
				}
				break;
			}
		}
		return true;
	}

	public float GetProgress()
	{
		if (_strWWW != null)
		{
			return _strWWW.progress;
		}
		return 0f;
	}

	public bool IsDone()
	{
		return _strWWW.isDone;
	}

	public void StartLoadFromWeb(string configFile)
	{
		_configFile = configFile;
		if (Application.platform == RuntimePlatform.OSXEditor || Application.platform == RuntimePlatform.WindowsEditor)
		{
			_strWWW = new WWW("file://" + Application.dataPath + "/../Deploy/" + FileUtil.GetFileName(configFile));
		}
		else if (Application.platform == RuntimePlatform.OSXPlayer || Application.platform == RuntimePlatform.WindowsPlayer)
		{
			_strWWW = new WWW("file://" + Application.dataPath + "/../../" + FileUtil.GetFileName(configFile));
		}
		else
		{
			_strWWW = new WWW(configFile);
		}
	}

	public void RetryLoadFromWeb()
	{
		if (Application.platform == RuntimePlatform.OSXEditor || Application.platform == RuntimePlatform.WindowsEditor)
		{
			_strWWW = new WWW("file://" + Application.dataPath + "/../Deploy/" + FileUtil.GetFileName(_configFile));
		}
		else if (Application.platform == RuntimePlatform.OSXPlayer || Application.platform == RuntimePlatform.WindowsPlayer)
		{
			_strWWW = new WWW("file://" + Application.dataPath + "/../../" + FileUtil.GetFileName(_configFile));
		}
		else
		{
			_strWWW = new WWW(_configFile);
		}
	}

	private void SetNextQuestion()
	{
		hotspotsEnabled = true;
		Color color = defaultColor;
		_currentAnswers[2].color = color;
		color = color;
		_currentAnswers[1].color = color;
		_currentAnswers[0].color = color;
		color = defaultColorGlow;
		_currentGlows[2].color = color;
		color = color;
		_currentGlows[1].color = color;
		_currentGlows[0].color = color;
		string[] newQuestion = GetNewQuestion();
		_currentQuestion.text = newQuestion[0];
		for (int i = 0; i < _currentAnswers.Length; i++)
		{
			_currentAnswers[i].text = "";
		}
		for (int j = 1; j < newQuestion.Length; j++)
		{
			_currentAnswers[j - 1].text = newQuestion[j];
		}
		if (_currentAnswers[2].text == "")
		{
			_currentAnswers[2].visible = false;
			_currentGlows[2].visible = false;
		}
		else
		{
			_currentAnswers[2].visible = true;
			_currentGlows[2].visible = true;
		}
	}

	private void FirstAnswerButtonHandle(object sender, MouseEventArgs args)
	{
		switch (args.Type)
		{
		case MouseInteraction.MouseOver:
			AudioSource.PlayClipAtPoint(mouseOver, Camera.main.transform.position, 0.5f);
			break;
		case MouseInteraction.DragOver:
			if (hotspotsEnabled)
			{
				_currentAnswers[0].color = overColor;
				_currentGlows[0].color = overColorGlow;
			}
			break;
		case MouseInteraction.MouseOut:
		case MouseInteraction.DragOut:
			if (hotspotsEnabled)
			{
				_currentAnswers[0].color = defaultColor;
				_currentGlows[0].color = defaultColorGlow;
			}
			break;
		case MouseInteraction.MouseUp:
			if (!hotspotsEnabled)
			{
				break;
			}
			hotspotsEnabled = false;
			if (GetCorrectAnswer(_currentQuestion.text, _currentAnswers[0].text))
			{
				_currentAnswers[0].color = correctColor;
				Color color = incorrectColor;
				_currentAnswers[2].color = color;
				_currentAnswers[1].color = color;
				_currentGlows[0].color = correctColorGlow;
				color = incorrectColorGlow;
				_currentGlows[2].color = color;
				_currentGlows[1].color = color;
				AudioSource.PlayClipAtPoint(triviaRight, Camera.main.transform.position, 0.5f);
			}
			else
			{
				if (GetCorrectAnswer(_currentQuestion.text, _currentAnswers[1].text))
				{
					_currentAnswers[1].color = correctColor;
					Color color = incorrectColor;
					_currentAnswers[2].color = color;
					_currentAnswers[0].color = color;
					_currentGlows[1].color = correctColorGlow;
					color = incorrectColorGlow;
					_currentGlows[2].color = color;
					_currentGlows[0].color = color;
				}
				if (GetCorrectAnswer(_currentQuestion.text, _currentAnswers[2].text))
				{
					_currentAnswers[2].color = correctColor;
					Color color = incorrectColor;
					_currentAnswers[1].color = color;
					_currentAnswers[0].color = color;
					_currentGlows[2].color = correctColorGlow;
					color = incorrectColorGlow;
					_currentGlows[1].color = color;
					_currentGlows[0].color = color;
				}
				AudioSource.PlayClipAtPoint(triviaWrong, Camera.main.transform.position, 0.5f);
			}
			Invoke("SetNextQuestion", durationBetweenQuestions);
			break;
		}
	}

	private void SecondAnswerButtonHandle(object sender, MouseEventArgs args)
	{
		switch (args.Type)
		{
		case MouseInteraction.MouseOver:
			AudioSource.PlayClipAtPoint(mouseOver, Camera.main.transform.position, 0.5f);
			break;
		case MouseInteraction.DragOver:
			if (hotspotsEnabled)
			{
				_currentAnswers[1].color = overColor;
				_currentGlows[1].color = overColorGlow;
			}
			break;
		case MouseInteraction.MouseOut:
		case MouseInteraction.DragOut:
			if (hotspotsEnabled)
			{
				_currentAnswers[1].color = defaultColor;
				_currentGlows[1].color = defaultColorGlow;
			}
			break;
		case MouseInteraction.MouseUp:
			if (!hotspotsEnabled)
			{
				break;
			}
			hotspotsEnabled = false;
			if (GetCorrectAnswer(_currentQuestion.text, _currentAnswers[1].text))
			{
				_currentAnswers[1].color = correctColor;
				Color color = incorrectColor;
				_currentAnswers[2].color = color;
				_currentAnswers[0].color = color;
				_currentGlows[1].color = correctColorGlow;
				color = incorrectColorGlow;
				_currentGlows[2].color = color;
				_currentGlows[0].color = color;
				AudioSource.PlayClipAtPoint(triviaRight, Camera.main.transform.position, 0.5f);
			}
			else
			{
				if (GetCorrectAnswer(_currentQuestion.text, _currentAnswers[0].text))
				{
					_currentAnswers[0].color = correctColor;
					Color color = incorrectColor;
					_currentAnswers[2].color = color;
					_currentAnswers[1].color = color;
					_currentGlows[0].color = correctColorGlow;
					color = incorrectColorGlow;
					_currentGlows[2].color = color;
					_currentGlows[1].color = color;
				}
				if (GetCorrectAnswer(_currentQuestion.text, _currentAnswers[2].text))
				{
					_currentAnswers[2].color = correctColor;
					Color color = incorrectColor;
					_currentAnswers[1].color = color;
					_currentAnswers[0].color = color;
					_currentGlows[2].color = correctColorGlow;
					color = incorrectColorGlow;
					_currentGlows[1].color = color;
					_currentGlows[0].color = color;
				}
				AudioSource.PlayClipAtPoint(triviaWrong, Camera.main.transform.position, 0.5f);
			}
			Invoke("SetNextQuestion", durationBetweenQuestions);
			break;
		}
	}

	private void ThirdAnswerButtonHandle(object sender, MouseEventArgs args)
	{
		if (!(_currentAnswers[2].text != ""))
		{
			return;
		}
		switch (args.Type)
		{
		case MouseInteraction.MouseOver:
			AudioSource.PlayClipAtPoint(mouseOver, Camera.main.transform.position, 0.5f);
			break;
		case MouseInteraction.DragOver:
			if (hotspotsEnabled)
			{
				_currentAnswers[2].color = overColor;
				_currentGlows[2].color = overColorGlow;
			}
			break;
		case MouseInteraction.MouseOut:
		case MouseInteraction.DragOut:
			if (hotspotsEnabled)
			{
				_currentAnswers[2].color = defaultColor;
				_currentGlows[2].color = defaultColorGlow;
			}
			break;
		case MouseInteraction.MouseUp:
			if (!hotspotsEnabled)
			{
				break;
			}
			hotspotsEnabled = false;
			if (GetCorrectAnswer(_currentQuestion.text, _currentAnswers[2].text))
			{
				_currentAnswers[2].color = correctColor;
				Color color = incorrectColor;
				_currentAnswers[1].color = color;
				_currentAnswers[0].color = color;
				_currentGlows[2].color = correctColorGlow;
				color = incorrectColorGlow;
				_currentGlows[1].color = color;
				_currentGlows[0].color = color;
				AudioSource.PlayClipAtPoint(triviaRight, Camera.main.transform.position, 0.5f);
			}
			else
			{
				if (GetCorrectAnswer(_currentQuestion.text, _currentAnswers[0].text))
				{
					_currentAnswers[0].color = correctColor;
					Color color = incorrectColor;
					_currentAnswers[2].color = color;
					_currentAnswers[1].color = color;
					_currentGlows[0].color = correctColorGlow;
					color = incorrectColorGlow;
					_currentGlows[2].color = color;
					_currentGlows[1].color = color;
				}
				if (GetCorrectAnswer(_currentQuestion.text, _currentAnswers[1].text))
				{
					_currentAnswers[1].color = correctColor;
					Color color = incorrectColor;
					_currentAnswers[2].color = color;
					_currentAnswers[0].color = color;
					_currentGlows[1].color = correctColorGlow;
					color = incorrectColorGlow;
					_currentGlows[2].color = color;
					_currentGlows[0].color = color;
				}
				AudioSource.PlayClipAtPoint(triviaWrong, Camera.main.transform.position, 0.5f);
			}
			Invoke("SetNextQuestion", durationBetweenQuestions);
			break;
		}
	}

	public static string[] GetNewQuestion()
	{
		int index = UnityEngine.Random.RandomRange(0, _questions.Count);
		string[] array = new string[_answers[index].Count + 1];
		array[0] = _questions[index];
		for (int i = 0; i < _answers[index].Count; i++)
		{
			array[i + 1] = _answers[index][i];
		}
		return array;
	}

	public bool GetCorrectAnswer(string questionToCheck, string answerToCheck)
	{
		for (int i = 0; i < _questions.Count; i++)
		{
			if (questionToCheck == _questions[i] && _correctAnswers[i] == answerToCheck)
			{
				return true;
			}
		}
		return false;
	}
}
