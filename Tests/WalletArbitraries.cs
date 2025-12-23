using FsCheck;
using FsCheck.FSharp;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WalletPropertyTesting.Domain;
using WalletPropertyTesting.Tests.Arbitraries;

namespace WalletPropertyTesting.Tests
{
    public static class WalletArbitraries
    {
        // Для всіх property-тестів, де параметр типу Money
        public static Arbitrary<Money> Money() =>
            MoneyGenerator.Money();

        // Для всіх property-тестів, де параметр типу WalletOperation або List<WalletOperation>
        public static Arbitrary<WalletOperation> WalletOperation() =>
            OperationGenerator.Operation();
    }
}
