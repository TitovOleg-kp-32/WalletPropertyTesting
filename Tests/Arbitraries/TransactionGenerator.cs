using FsCheck;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using FsCheck.Fluent;
using WalletPropertyTesting.Domain;

namespace WalletPropertyTesting.Tests.Arbitraries
{
    public static class TransactionGenerator
    {
        public static Arbitrary<Transaction> Transaction()
        {
            var moneyGen = MoneyGenerator.Money().Generator;
            var typeGen = Gen.Elements(TransactionType.Deposit, TransactionType.Withdraw);

            var txGen =
                from m in moneyGen
                from t in typeGen
                select (t == TransactionType.Deposit)
                    ? WalletPropertyTesting.Domain.Transaction.Deposit(m)
                    : WalletPropertyTesting.Domain.Transaction.Withdraw(m);

            return Arb.From(txGen);
        }
    }
}

