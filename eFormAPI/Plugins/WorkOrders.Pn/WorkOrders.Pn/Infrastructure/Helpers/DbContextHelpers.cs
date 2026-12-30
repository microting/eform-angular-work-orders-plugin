﻿// Copyright (c) 2007 - 2020 Microting A/S
// Licensed under the Microting Noncommercial License 1.0.0. Companies and public bodies need a contract.
// See LICENSE and COMMERCIAL-LICENSE.md.

 using Microting.WorkOrderBase.Infrastructure.Data;
 using Microting.WorkOrderBase.Infrastructure.Data.Factories;

 namespace WorkOrders.Pn.Infrastructure.Helpers
{
    public class DbContextHelper
    {
        private string ConnectionString { get; }

        public DbContextHelper(string connectionString)
        {
            ConnectionString = connectionString;
        }

        public WorkOrderPnDbContext GetDbContext()
        {
            WorkOrderPnContextFactory contextFactory = new WorkOrderPnContextFactory();

            return contextFactory.CreateDbContext(new[] { ConnectionString });
        }
    }
}
