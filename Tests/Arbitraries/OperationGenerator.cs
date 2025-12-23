using FsCheck;
using FsCheck.Fluent;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WalletPropertyTesting.Tests.Arbitraries
{
    public enum WalletOpType { Deposit, Withdraw }

    public record WalletOperation(WalletOpType Type, decimal Amount);

    public static class OperationGenerator
    {
        public static Arbitrary<WalletOperation> Operation()
        {
            var typeGen = Gen.Elements(WalletOpType.Deposit, WalletOpType.Withdraw);

            // 0.00 .. 5000.00
            var amountGen =
                Gen.OneOf(
                    Gen.Constant(0m),
                    Gen.Constant(0.01m),
                    Gen.Choose(0, 500_000).Select(i => (decimal)i / 100m)
                );

            var opGen =
                from t in typeGen
                from a in amountGen
                select new WalletOperation(t, a);

            return Arb.From(opGen);
        }
    }
}

