# Azure account

For this workshop, use a classic [Azure free account](https://azure.microsoft.com/pricing/purchase-options/azure-account?icid=azurefreeaccount).

:warning: Do not use an `Azure for Students` subscription. Some resources used in this workshop, such as Azure Static Web Apps, are not available in the regions we need.

## Why do I need a credit card?

Azure asks for a credit card to verify your identity when you create a free account.

The free account includes credits for the first 30 days. A spending limit equal to the credit amount is enabled by default. If you use all the credits, Azure disables the resources instead of charging your card.

:bulb: Only upgrade your account to pay-as-you-go or remove the spending limit if you knowingly accept charges.

## My card is refused

Some cards are refused during account creation. For instance, N26 cards were refused in previous sessions.

In that case, share the subscription of one of your classmates:

- Your classmate keeps the Azure setup on their side
- They add a federated credential for your GitHub repository on their managed identity
- Use their client ID, subscription ID and tenant ID in your GitHub secrets
- Use your own resource identifier so that you get your own resource group

Ask your teacher if you are not sure what to duplicate.

:warning: The subscription owner remains responsible for its costs and must [clean it up](./azure_cleanup.md) at the end of the workshop.

## Create your account

:one: Go to the [Azure free account page](https://azure.microsoft.com/pricing/purchase-options/azure-account?icid=azurefreeaccount)

:two: Click on `Try Azure for free` or `Start free`

:three: Sign in with your Microsoft account, or create one

:four: Fill in your information and verify your identity with your credit card

:five: Connect to the [Azure Portal](https://portal.azure.com/#home)

![azure_portal](./assets/azure_portal.png)

:six: Through the search bar, look for the `Subscriptions` service

:seven: Check that your free subscription is displayed

Tadah ! :sparkles:

Once you have finished the exercises and sent your fork to your teacher, follow the [cleanup guide](./azure_cleanup.md) to remove your resources and cancel your subscription. :broom:
