using System;

[Serializable]
public class WeaponCustomData
{
	public CryptoInt FaceDamage = -1;

	public CryptoInt BodyDamage = -1;

	public CryptoInt HandDamage = -1;

	public CryptoInt LegDamage = -1;

	public CryptoInt Ammo = -1;

	public CryptoInt AmmoTotal = -1;

	public CryptoInt AmmoMax = -1;

	public CryptoInt Skin = -1;

	public CryptoBool FireStat = false;

	public CryptoInt FireStatCounter = -1;

	public CryptoInt[] Stickers = new CryptoInt[0];
}
