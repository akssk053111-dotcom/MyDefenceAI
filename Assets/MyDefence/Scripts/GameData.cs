public static class GameData
{
    private const int StartMoney = 400;

    public static int money { get; private set; } = StartMoney;

    // Play를 누를 때마다 소지금을 초기값으로 되돌린다.
    // (이 프로젝트는 Domain Reload가 꺼져 있어서 static 값이 이전 Play에서 그대로 남는다)
    [UnityEngine.RuntimeInitializeOnLoadMethod(UnityEngine.RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void ResetOnPlay()
    {
        money = StartMoney;
    }

    public static bool UseMoney(int amount)
    {
        if (amount < 0)
        {
            return false;
        }

        if (!HasEnoughMoney(amount))
        {
            return false;
        }

        money -= amount;
        return true;
    }

    public static void AddMoney(int amount)
    {
        if (amount < 0)
        {
            return;
        }

        money = (int)System.Math.Min((long)money + amount, int.MaxValue);
    }

    public static bool HasEnoughMoney(int amount)
    {
        return amount >= 0 && money >= amount;
    }
}
