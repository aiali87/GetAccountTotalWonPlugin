# GetAccountTotalWonPlugin

A Dynamics 365 / Dataverse plug-in that powers a Custom API: give it an Account ID, and it returns the total of that account's Won Opportunities.

## What it does

- Custom API: `cr581_GetAccountTotalWon` (Global, Is Function = Yes)
- Input: `AccountId` (Guid, required) — the account to total
- Output: `TotalWon` (Money)
- The plug-in queries Opportunities where the parent account matches and the state is Won, adds up Actual Revenue (falling back to Estimated Revenue when Actual is empty), and returns the sum. It changes nothing in CRM — it only reads and returns a number.

## How it is connected

The assembly is registered in the Plug-in Registration Tool with no step. The Custom API record's Plugin Type points to `GetAccountTotalWonPlugin.GetAccountTotalWon`, so Dataverse runs this class when the API is called.

## Tested

Called with the XrmToolBox Custom API Tester for the "Plugin Test Company" account. Returned TotalWon = $35,991.00, matching the account's Total Won Opportunities field exactly.

## Tech

C#, .NET Framework 4.8, Microsoft.CrmSdk.CoreAssemblies, Dynamics 365 / Dataverse, Custom API, XrmToolBox Custom API Tester.
