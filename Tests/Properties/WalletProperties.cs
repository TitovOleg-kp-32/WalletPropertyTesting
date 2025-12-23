using FsCheck.Xunit;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WalletPropertyTesting.Domain;

namespace WalletPropertyTesting.Tests.Properties
{
    public class WalletProperties
    {
        [Property(Arbitrary = new[] { typeof(WalletArbitraries) })]
        public bool P01_Deposit_IncreasesBalance_AndAddsHistory(Money amount)
        {
            var w = new Wallet();
            var before = w.Balance.Amount;

            w.Deposit(amount);

            return w.Balance.Amount == before + amount.Amount
                   && w.History.Count == 1
                   && w.History.Last().Type == TransactionType.Deposit
                   && w.History.Last().Amount.Amount == amount.Amount;
        }

        [Property(Arbitrary = new[] { typeof(WalletArbitraries) })]
        public bool P02_Withdraw_WhenEnoughFunds_DecreasesBalance_AndAddsHistory(Money amount, Money extra)
        {
            var w = new Wallet();

            // забезпечуємо достатній баланс
            var topUp = new Money(amount.Amount + extra.Amount + 0.01m);
            w.Deposit(topUp);

            var before = w.Balance.Amount;
            w.Withdraw(amount);

            return w.Balance.Amount == before - amount.Amount
                   && w.History.Count == 2
                   && w.History.Last().Type == TransactionType.Withdraw
                   && w.History.Last().Amount.Amount == amount.Amount;
        }

        [Property(Arbitrary = new[] { typeof(WalletArbitraries) })]
        public bool P03_Withdraw_WhenInsufficientFunds_DoesNotChangeBalanceOrHistory(Money anyMoney)
        {
            var w = new Wallet();
            var beforeBalance = w.Balance.Amount;
            var beforeHistory = w.History.Count;

            // робимо суму гарантовано > 0 (і > балансу, бо баланс 0)
            var withdrawAmount = new Money(anyMoney.Amount + 0.01m);

            try
            {
                w.Withdraw(withdrawAmount);
            }
            catch (InvalidOperationException)
            {}

            return w.Balance.Amount == beforeBalance && w.History.Count == beforeHistory;
        }

        [Property(Arbitrary = new[] { typeof(WalletArbitraries) })]
        public bool P04_DepositThenWithdraw_SameAmount_RestoresBalance(Money amount)
        {
            var w = new Wallet();
            var before = w.Balance.Amount;

            w.Deposit(amount);
            w.Withdraw(amount);

            return w.Balance.Amount == before && w.History.Count == 2;
        }

        [Property(Arbitrary = new[] { typeof(WalletArbitraries) })]
        public bool P05_TransactionTimestamp_IsUtcAfterDeposit(Money amount)
        {
            var w = new Wallet();
            w.Deposit(amount);

            return w.History.Last().Timestamp.Kind == DateTimeKind.Utc;
        }
    }
}

