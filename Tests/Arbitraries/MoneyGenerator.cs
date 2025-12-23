using FsCheck;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WalletPropertyTesting.Domain;
using FsCheck.Fluent;


namespace WalletPropertyTesting.Tests.Arbitraries
{
    public static class MoneyGenerator
    {
        public static Arbitrary<Money> Money()
        {
            // 0.00 .. 10000.00 з 2 знаками після коми + кілька "крайових" значень
            var amountGen =
                Gen.OneOf(
                    Gen.Constant(0m),
                    Gen.Constant(0.01m),
                    Gen.Constant(1m),
                    Gen.Constant(10m),
                    Gen.Choose(0, 1_000_000).Select(i => (decimal)i / 100m)
                );

            var moneyGen = amountGen.Select(a => new Money(a));
            return Arb.From(moneyGen);
        }
    }
}

