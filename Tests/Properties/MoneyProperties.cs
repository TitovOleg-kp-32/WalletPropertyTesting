using FsCheck.Xunit;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WalletPropertyTesting.Domain;

namespace WalletPropertyTesting.Tests.Properties
{
    public class MoneyProperties
    {
        [Property]
        public bool P01_NegativeAmount_ShouldThrowArgumentException(uint u)
        {
            // робимо гарантовано від’ємну суму (<0)
            var negative = -(((decimal)u + 1m) / 100m);

            try
            {
                _ = new Money(negative);
                return false; // якщо не впало — погано
            }
            catch (ArgumentException)
            {
                return true;
            }
        }

        [Property(Arbitrary = new[] { typeof(WalletArbitraries) })]
        public bool P02_Addition_ShouldSumAmounts(Money a, Money b)
        {
            var sum = a + b;
            return sum.Amount == a.Amount + b.Amount;
        }

        [Property(Arbitrary = new[] { typeof(WalletArbitraries) })]
        public bool P03_Subtraction_WhenEnoughFunds_ShouldBeCorrect(Money a, Money b)
        {
            // гарантуємо, що left >= right
            var left = (a.Amount >= b.Amount) ? a : b;
            var right = (a.Amount >= b.Amount) ? b : a;

            var diff = left - right;
            return diff.Amount == left.Amount - right.Amount;
        }

        [Property(Arbitrary = new[] { typeof(WalletArbitraries) })]
        public bool P04_Subtraction_WhenInsufficientFunds_ShouldThrow(Money a, Money b)
        {
            // гарантуємо, що right > left
            var left = (a.Amount < b.Amount) ? a : b;
            var right = (a.Amount < b.Amount) ? b : a;

            // якщо випадково рівні — робимо right трохи більшим
            if (right.Amount == left.Amount)
                right = new Money(right.Amount + 0.01m);

            try
            {
                _ = left - right;
                return false;
            }
            catch (InvalidOperationException)
            {
                return true;
            }
        }
    }
}

