using Prueba_tecnica.Models;

namespace Prueba_tecnica.Services;

public class CalorieMinWeightSolver
{
    public static Result Solve(List<Item> Item, int Cmin, int Wmax)
    {
        if (Cmin <= 0)
        {
            return new Result
            {
                Feasible = true,
                Message = "No se requieren calorías.",
                TotalWeight = 0,
                TotalCalories = 0
            };
        }

        int target = Cmin;
        int n = Item.Count;
        const int INF = int.MaxValue / 4;

        int[] dp = Enumerable.Repeat(INF, target + 1).ToArray();
        (int prevC, int itemIdx)[] parent = new (int, int)[target + 1];
        for (int i = 0; i <= target; i++) parent[i] = (-1, -1);

        dp[0] = 0;

        for (int i = 0; i < n; i++)
        {
            int w = Item[i].Weight;
            int cal = Item[i].Calories;

            for (int c = target; c >= 0; c--)
            {
                if (dp[c] == INF) continue;
                int newC = Math.Min(target, c + cal);
                int newW = dp[c] + w;

                if (newW < dp[newC])
                {
                    dp[newC] = newW;
                    parent[newC] = (c, i);
                }
            }
        }

        if (dp[target] == INF)
        {
            return new Result { Feasible = false, Message = "No se alcanzan las calorías." };
        }

        if (dp[target] > Wmax)
        {
            return new Result
            {
                Feasible = false,
                Message = $"El peso mínimo requerido es {dp[target]}, mayor al máximo {Wmax}"
            };
        }

        List<Item> chosenItem = new();
        int cur = target;
        while (cur != 0)
        {
            var (prev, idx) = parent[cur];
            if (prev == -1 || idx == -1) break;
            chosenItem.Add(Item[idx]);
            cur = prev;
        }
        chosenItem.Reverse();

        return new Result
        {
            Feasible = true,
            ChosenItems = chosenItem,
            TotalWeight = chosenItem.Sum(i => i.Weight),
            TotalCalories = chosenItem.Sum(i => i.Calories),
            Message = "Solución encontrada"
        };
    }
}
