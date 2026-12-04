# Clean up your Azure subscription

Clean up your Azure subscription only once you have finished the exercises and sent your fork to your teacher.

:warning: Your exercises are graded from your fork. Do not clean up before sending it.

## Delete workshop resources

Deleting a resource group deletes every resource inside it.

:one: Connect to the [Azure Portal](https://portal.azure.com/#home)

:two: Through the search bar, look for the `Resource groups` service

:three: Delete the following resource groups:
- `rg-parkndeploy-<yourIdentifier>`: application resources
- `rg-uai-<yourIdentifier>`: managed identity used by GitHub Actions
- any other resource group you created for the bonus exercises

:four: For each resource group, click on `Delete resource group`, type its name, then click on `Delete`

:bulb: Resource group deletion can take several minutes. Refresh the page until it no longer appears.

## Cancel the subscription

If you do not need Azure anymore, cancel the subscription:

:one: Through the search bar, look for the `Subscriptions` service

:two: Select the subscription used for ParkNDeploy

:three: Click on `Cancel subscription`, then follow the instructions

After cancellation, billing stops immediately. The `Delete subscription` option becomes available three days later.

:warning: Before canceling, make sure you no longer need any resource or data in this subscription.

For more details, see Microsoft's [cancel and delete your Azure subscription](https://learn.microsoft.com/azure/cost-management-billing/manage/cancel-azure-subscription) documentation.
