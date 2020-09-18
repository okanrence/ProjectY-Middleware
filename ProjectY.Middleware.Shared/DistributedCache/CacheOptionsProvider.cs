using System;
using System.Collections.Generic;
using System.Text;

namespace ProjectY.Middleware.Shared.DistributedCache
{

    public enum CacheEnum
    {
        Banks = 1,
        Bvn,
        RelationshipManager,
        BillerProducts,
        Billers,
        AirtimeBillers,
        Categories,
        UserAccount,
        BankBranches,
        PrefetchedAccounts
    }


    public class CacheOptionsProvider : ICacheOptionsProvider
    {
        readonly IDictionary<CacheEnum, CacheOptions> _cacheOptions = new Dictionary<CacheEnum, CacheOptions>();


        public CacheOptionsProvider()
        {
            _cacheOptions.Add(CacheEnum.Banks, new CacheOptions()
            {
                Identifier = "other-banks",
                AbsoluteExpirySeconds = 864000 * 30,
                SlidingExpirySeconds = 864000
            });

            _cacheOptions.Add(CacheEnum.AirtimeBillers, new CacheOptions()
            {
                Identifier = "airtime-billers",
                AbsoluteExpirySeconds = 864000 * 30,
                SlidingExpirySeconds = 864000
            });

            _cacheOptions.Add(CacheEnum.BillerProducts, new CacheOptions()
            {
                Identifier = "biller-products",
                AbsoluteExpirySeconds = 864000 * 30,
                SlidingExpirySeconds = 864000
            });

            _cacheOptions.Add(CacheEnum.Billers, new CacheOptions()
            {
                Identifier = "billers",
                AbsoluteExpirySeconds = 864000 * 30,
                SlidingExpirySeconds = 864000
            });

            _cacheOptions.Add(CacheEnum.Bvn, new CacheOptions()
            {
                Identifier = "bvn",
                AbsoluteExpirySeconds = 86400 ,
                SlidingExpirySeconds = 86400
            });

            _cacheOptions.Add(CacheEnum.Categories, new CacheOptions()
            {
                Identifier = "biller-categories",
                AbsoluteExpirySeconds = 864000 * 30,
                SlidingExpirySeconds = 864000
            });

            _cacheOptions.Add(CacheEnum.RelationshipManager, new CacheOptions()
            {
                Identifier = "rm",
                AbsoluteExpirySeconds = 864000 * 30,
                SlidingExpirySeconds = 864000
            });

            _cacheOptions.Add(CacheEnum.UserAccount, new CacheOptions()
            {
                Identifier = "ACCT",
                AbsoluteExpirySeconds = 600,
                SlidingExpirySeconds = 600
            });
            
            _cacheOptions.Add(CacheEnum.BankBranches, new CacheOptions()
            {
                Identifier = "branchlist",
                AbsoluteExpirySeconds = 864000 * 30,
                SlidingExpirySeconds = 864000
            });

            _cacheOptions.Add(CacheEnum.PrefetchedAccounts, new CacheOptions()
            {
                Identifier = "preAct",
                AbsoluteExpirySeconds = 180,
                SlidingExpirySeconds = 120
            });

        }
        public CacheOptions GetOptions(CacheEnum key)
        {
            if (!_cacheOptions.ContainsKey(key))
                throw new Exception("Cache item not found");

            return _cacheOptions[key];
        }


    }

}



