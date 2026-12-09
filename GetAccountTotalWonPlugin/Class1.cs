using System;
using Microsoft.Xrm.Sdk;
using Microsoft.Xrm.Sdk.Query;

namespace GetAccountTotalWonPlugin
{
    public class GetAccountTotalWon : IPlugin
    {
        public void Execute(IServiceProvider serviceProvider)
        {
            ITracingService tracingService =
                (ITracingService)serviceProvider.GetService(typeof(ITracingService));

            IPluginExecutionContext context =
                (IPluginExecutionContext)serviceProvider.GetService(typeof(IPluginExecutionContext));

            IOrganizationServiceFactory factory =
                (IOrganizationServiceFactory)serviceProvider.GetService(typeof(IOrganizationServiceFactory));

            IOrganizationService service = factory.CreateOrganizationService(context.UserId);

            tracingService.Trace("GetAccountTotalWon: Start");
            tracingService.Trace("Message: " + context.MessageName);

            if (context.Depth > 1)
            {
                tracingService.Trace("Depth greater than 1. Stopping to prevent a loop.");
                return;
            }

            // Show exactly which input keys Dataverse sent, so we can
            // check the AccountId key name (see the note at the top).
            foreach (string key in context.InputParameters.Keys)
            {
                tracingService.Trace("Input key: " + key);
            }

            if (!context.InputParameters.Contains("cr581_AccountId"))
            {
                tracingService.Trace("No AccountId input found. Stopping.");
                throw new InvalidPluginExecutionException("AccountId is required.");
            }

            Guid accountId = (Guid)context.InputParameters["cr581_AccountId"];
            tracingService.Trace("Account ID: " + accountId);

            QueryExpression query = new QueryExpression("opportunity");
            query.ColumnSet = new ColumnSet("actualvalue", "estimatedvalue");
            query.Criteria.AddCondition("parentaccountid", ConditionOperator.Equal, accountId);
            query.Criteria.AddCondition("statecode", ConditionOperator.Equal, 1);

            EntityCollection results = service.RetrieveMultiple(query);
            tracingService.Trace("Won Opportunities found: " + results.Entities.Count);

            decimal total = 0;

            foreach (Entity opp in results.Entities)
            {
                Money actual = opp.GetAttributeValue<Money>("actualvalue");
                Money estimated = opp.GetAttributeValue<Money>("estimatedvalue");

                decimal amount = 0;

                if (actual != null)
                {
                    amount = actual.Value;
                }
                else if (estimated != null)
                {
                    amount = estimated.Value;
                }

                tracingService.Trace("Adding: " + amount);
                total = total + amount;
            }

            tracingService.Trace("New total: " + total);

            context.OutputParameters["cr581_TotalWon"] = new Money(total);

            tracingService.Trace("GetAccountTotalWon: End");
        }
    }
}