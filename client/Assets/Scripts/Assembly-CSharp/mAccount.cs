using System;
using AppodealAds.Unity.Api;
using UnityEngine;

public class mAccount : MonoBehaviour
{
	public CryptoString WebClientID;

	private void Start()
	{
		if (AccountManager.IsOfflineProfile)
		{
			return;
		}
		if ((bool)AccountManager.isConnect)
		{
			return;
		}
		AndroidGoogleSignIn.SignIn(WebClientID, () =>
		{
			Start2();
		}, (string error) =>
		{
			TimerManager.In(0.5f, () =>
			{
				Start();
			});
		});
	}

	private void Start2()
	{
		string email = AndroidGoogleSignIn.Account.Email;
		if (string.IsNullOrEmpty(email))
		{
			mPopUp.ShowPopup(Localization.Get("Error") + ": " + Localization.Get("Your device is not found a Google Account"), "Account", Localization.Get("Exit"), Exit, Localization.Get("Connect"), Start);
			return;
		}
		mPopUp.SetActiveWait(true, Localization.Get("Connect to the account") + ": " + email.Remove(email.LastIndexOf("@")));
		TimerManager.In(0.2f, () =>
		{
			AccountManager.Login(email, Login, LoginError);
		});
	}

	private void Login(bool isCreated)
	{
		if (isCreated)
		{
			mPopUp.SetActiveWait(false);
			EventManager.Dispatch("AccountUpdate");
			WeaponManager.UpdateData();
			UserSettings userSettings = new UserSettings();
			userSettings.setUserId(AccountManager.AccountID);
			if (string.IsNullOrEmpty(AccountManager.instance.Data.AccountName) || AccountManager.instance.Data.AccountName.ToString() == " ")
			{
				SetPlayerName((string playerName) =>
				{
					AccountManager.UpdateName(playerName, SetPlayerNameComplete, SetPlayerNameError);
					mPopUp.ShowText(Localization.Get("Please wait") + "...");
				});
			}
		}
		else
		{
			mPopUp.SetActiveWait(false);
			mPopUp.ShowText(Localization.Get("Please wait") + "...");
			SetPlayerName((string playerName) =>
			{
				AccountManager.Register(playerName, RegisterComplete, RegisterError);
				mPopUp.ShowText(Localization.Get("Please wait") + "...");
			});
		}
	}

	private void LoginError(string error)
	{
		mPopUp.ShowPopup(Localization.Get("Error") + ": " + error, "Account", Localization.Get("Exit"), Exit, Localization.Get("Connect"), LoginErrorTry);
		mPopUp.SetActiveWait(false);
	}

	private void LoginErrorTry()
	{
		if (mPopUp.ActivePopup)
		{
			mPopUp.HideAll("Menu");
		}
		AccountManager.Login(Login, LoginError);
		mPopUp.SetActiveWait(true, Localization.Get("Connect to the account") + ": " + AccountManager.AccountID);
	}

	private void RegisterComplete()
	{
		EventManager.Dispatch("AccountUpdate");
		WeaponManager.UpdateData();
		mPopUp.HideAll("Menu");
	}

	private void RegisterError(string error)
	{
		mPopUp.ShowPopup(Localization.Get("Error") + ": " + error, "Account", Localization.Get("Exit"), Exit, Localization.Get("Connect"), RegisterErrorTry);
	}

	private void RegisterErrorTry()
	{
		if (mPopUp.ActivePopup)
		{
			mPopUp.HideAll("Menu");
		}
		SetPlayerName((string playerName) =>
		{
			AccountManager.Register(playerName, RegisterComplete, RegisterError);
			mPopUp.ShowText(Localization.Get("Please wait") + "...");
		});
	}

	private void SetPlayerName(Action<string> action)
	{
		mPopUp.SetActiveWait(false);
		mPopUp.ShowInput(string.Empty, Localization.Get("ChangeName"), 12, UIInput.KeyboardType.Default, SetPlayerNameSubmit, SetPlayerNameChange, Localization.Get("Back"), null, "Ok", () =>
		{
			SetPlayerNameSave(action);
		});
	}

	private void SetPlayerNameSave(Action<string> action)
	{
		string text = NGUIText.StripSymbols(mPopUp.GetInputText());
		string text2 = mChangeName.UpdateSymbols(text, true);
		if (text != text2)
		{
			mPopUp.SetInputText(text2);
		}
		else if (text.Length <= 3 || text == "Null" || text[0].ToString() == " " || text[text.Length - 1].ToString() == " ")
		{
			text = "Player " + UnityEngine.Random.Range(0, 99999);
			mPopUp.SetInputText(text);
		}
		else if (action != null)
		{
			action(text);
		}
	}

	private void SetPlayerNameSubmit()
	{
		string text = mPopUp.GetInputText();
		if (text.Length <= 3 || text == "Null" || text[0].ToString() == " " || text[text.Length - 1].ToString() == " ")
		{
			text = "Player " + UnityEngine.Random.Range(0, 99999);
		}
		text = NGUIText.StripSymbols(text);
		mPopUp.SetInputText(text);
	}

	private void SetPlayerNameChange()
	{
		string inputText = mPopUp.GetInputText();
		string text = mChangeName.UpdateSymbols(inputText, true);
		if (inputText != text)
		{
			mPopUp.SetInputText(text);
		}
	}

	private void SetPlayerNameComplete(string playerName)
	{
		EventManager.Dispatch("AccountUpdate");
		WeaponManager.UpdateData();
		mPopUp.HideAll("Menu");
	}

	private void SetPlayerNameError(string error)
	{
		SetPlayerName((string playerName) =>
		{
			AccountManager.UpdateName(playerName, SetPlayerNameComplete, SetPlayerNameError);
			mPopUp.ShowText(Localization.Get("Please wait") + "...");
		});
		string text = error;
		if (text == "Name already taken")
		{
			text = Localization.Get("Name already taken");
		}
		UIToast.Show(Localization.Get("Error") + ": " + text, 3f);
	}

	private void Exit()
	{
		Application.Quit();
	}
}
