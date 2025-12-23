using FsCheck.Xunit;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WalletPropertyTesting.Domain;

namespace WalletPropertyTesting.Tests.Properties
{
    public class RepositoryProperties
    {
        [Property]
        public bool P01_SaveThenGet_ReturnsWalletWithSameId()
        {
            var repo = new InMemoryWalletRepository();
            var w = new Wallet();

            repo.Save(w);
            var loaded = repo.Get(w.Id);

            return loaded.Id == w.Id && loaded.Balance.Amount == w.Balance.Amount;
        }

        [Property]
        public bool P02_GetUnknownWallet_ShouldThrowKeyNotFound()
        {
            var repo = new InMemoryWalletRepository();
            var id = Guid.NewGuid();

            try
            {
                _ = repo.Get(id);
                return false;
            }
            catch (System.Collections.Generic.KeyNotFoundException)
            {
                return true;
            }
        }

        [Property]
        public bool P03_All_ShouldContainSavedWallets()
        {
            var repo = new InMemoryWalletRepository();
            var w1 = new Wallet();
            var w2 = new Wallet();

            repo.Save(w1);
            repo.Save(w2);

            var all = repo.All().Select(x => x.Id).ToList();
            return all.Contains(w1.Id) && all.Contains(w2.Id);
        }

        [Property]
        public bool P04_WalletService_CreateWallet_SavesToRepository()
        {
            var repo = new InMemoryWalletRepository();
            var service = new WalletService(repo);

            var created = service.CreateWallet();
            var fromRepo = repo.Get(created.Id);

            return fromRepo.Id == created.Id;
        }
    }
}
