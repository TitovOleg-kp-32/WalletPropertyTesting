using FsCheck.Xunit;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WalletPropertyTesting.Domain;
using WalletPropertyTesting.Tests.Arbitraries;

namespace WalletPropertyTesting.Tests.Properties
{
    public class SequenceProperties
    {
        [Property(Arbitrary = new[] { typeof(WalletArbitraries) })]
        public bool P01_Sequence_BalanceMatchesModel(List<WalletOperation> ops)
        {
            var w = new Wallet();
            decimal model = 0m;

            foreach (var op in ops)
            {
                if (op.Type == WalletOpType.Deposit)
                {
                    w.Deposit(new Money(op.Amount));
                    model += op.Amount;
                }
                else
                {
                    // Withdraw: якщо грошей не вистачає — в Domain буде InvalidOperationException
                    try
                    {
                        w.Withdraw(new Money(op.Amount));
                        model -= op.Amount;
                    }
                    catch (InvalidOperationException)
                    {
                        // модель теж не змінюємо (операція “неуспішна”)
                    }
                }
            }

            return w.Balance.Amount == model;
        }

        [Property(Arbitrary = new[] { typeof(WalletArbitraries) })]
        public bool P02_Sequence_HistoryCountEqualsSuccessfulOperations(List<WalletOperation> ops)
        {
            var w = new Wallet();
            decimal model = 0m;
            int success = 0;

            foreach (var op in ops)
            {
                if (op.Type == WalletOpType.Deposit)
                {
                    w.Deposit(new Money(op.Amount));
                    model += op.Amount;
                    success++;
                }
                else
                {
                    try
                    {
                        w.Withdraw(new Money(op.Amount));
                        model -= op.Amount;
                        success++;
                    }
                    catch (InvalidOperationException)
                    {
                        // неуспішно → не додається транзакція
                    }
                }
            }

            return w.History.Count == success;
        }
    }
}

