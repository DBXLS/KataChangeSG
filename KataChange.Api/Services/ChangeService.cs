using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace KataChange.Api.Services
{
    public record ChangeResult(bool Success, string Message, Dictionary<int, int>? Breakdown);

    public static class ChangeService
    {
        public static ChangeResult MakeChange(int price, int paid, int[] denominations)
        {
            if (paid < price)
                return new ChangeResult(false, "Montant donné insuffisant.", null);

            int change = paid - price;

            if (change == 0)
                return new ChangeResult(true, "Aucune monnaie à rendre.", new Dictionary<int, int>());

            var breakdown = MakeChangeDP(change, denominations);

            if (breakdown == null)
                return new ChangeResult(false, "Rendu impossible avec ces coupures.", null);

            return new ChangeResult(true, $"Monnaie à rendre : {change} €", breakdown);
        }

        private static Dictionary<int, int>? MakeChangeDP(int amount, int[] coins)
        {
            int INF = int.MaxValue / 2;
            int[] dp = new int[amount + 1];
            int[] prev = new int[amount + 1];

            for (int i = 1; i <= amount; i++)
            {
                dp[i] = INF;
                prev[i] = -1;
            }
            dp[0] = 0;

            for (int x = 1; x <= amount; x++)
            {
                foreach (int c in coins.Where(c => c > 0))
                {
                    if (x >= c && dp[x - c] + 1 < dp[x])
                    {
                        dp[x] = dp[x - c] + 1;
                        prev[x] = c;
                    }
                }
            }

            if (dp[amount] >= INF) return null;

            var res = new Dictionary<int, int>();
            int cur = amount;
            while (cur > 0)
            {
                int c = prev[cur];
                if (c <= 0) return null;
                if (!res.ContainsKey(c)) res[c] = 0;
                res[c]++;
                cur -= c;
            }

            return res;
        }
    }
}
