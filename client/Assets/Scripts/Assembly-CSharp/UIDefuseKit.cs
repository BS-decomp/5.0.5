using UnityEngine;

public class UIDefuseKit : MonoBehaviour
{
	public static bool DefuseKit;

	public UISprite DefuseKitButton;

	private void OnEnable()
	{
		DefuseKitButton.cachedGameObject.SetActive(PlayerInput.instance.PlayerTeam == Team.Blue);
		DefuseKitButton.alpha = ((!DefuseKit) ? 1f : 0.5f);
	}

	private void OnDestroy()
	{
		DefuseKit = false;
	}

	public void OnClick()
	{
		if (!DefuseKit)
		{
			if (UIBuyWeapon.Money < 400)
			{
				UIToast.Show(Localization.Get("Not enough money"));
				return;
			}
			UIBuyWeapon.Money -= 400;
			DefuseKit = true;
			DefuseKitButton.alpha = 0.5f;
		}
	}
}
