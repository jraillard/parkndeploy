# Preamble : Studying DevOps a bit

This part aims to describe some technical terms we'll use a lot and express what will be exactly the purpose of this workshop.

## ***How would you define DevOps ?***

&rarr; I kinda like the [Microsoft one](https://azure.microsoft.com/resources/cloud-computing-dictionary/what-is-devops) which says that it's the union of processes and technologies from development (Dev) and operations (Ops) teams in order to accelerate the delivery of high-quality products to their customers.

That means that `DevOps` covers the whole application lifecycle : 
- `PLAN` : Ideate, define features and track progress and bugs using agile development, kanban boards and KPI dashboard
- `DEVELOP` : Develop code in teams (write, test, review, integration), build artifacts (application packages), use automations (tests, formatting, security checks)
- `DELIVER` : Deploy your application consistently and reliably, configure managed infrastructure, be able to deliver frequently
- `OPERATE` : Maintain, control and get feedback on your application through monitoring, alerting and troubleshooting on production environments

`DevOps` is not just in vogue; it is a proven methodology. :star:

In this initiation course we will focus on :
- `DEVELOP` : Be able to package both frontend and backend into deployable artifacts
- `DELIVER` : Provision an Azure Infrastructure and deploy your artifacts in it to always be able to find a parking spot in Angers :sparkles:


## Infrastructure as Code

Infrastructure as Code or `IaC` means that we will be allowed to create our Infrastructure, in Azure for our case, using code.

There are two ways of doing IaC :
- `imperative` : you'll have to describe each step to end with the desired infrastructure (think like an algorithm)
- `declarative` : you'll have to define the desired state and the tool you're using will be responsible for executing needed steps

> :bulb: Most of the time, you'll look for declarative instead of imperative as it is easier to read, maintain and evolve; but sometimes you won't be able to.

Here's a non-exhaustive list of IaC tools :
- Ansible (imperative, declarative in some ways)
- Terraform (declarative)
- Bicep (declarative)

## Continuous Integration

Continuous Integration, or `CI`, is a process that allows developers to gather all their work into a single or multiple deployable artifacts.

You'll likely hear about ***CI pipelines*** as it could be schematized as a pipe starting with an event (Pull Request, git tag, deployment button, etc.), passing through integration steps : check for the application to still be buildable, running automated tests (unit, integration, security), code formatting and ending with one or more packages.

> :bulb: In this workshop, we talk about **Pull Requests (PR)** as it is the GitHub name. Other platforms, such as GitLab, call them **Merge Requests (MR)**.

Packages can be of different shapes : zip files, images, docker images, vm images and should be made in order to be directly (or simply) deployable without any modifications. In that way, CI pipelines are usually followed by `CD pipelines` (Continuous Deployment pipelines).

Platforms hosting your code usually offer a way of writing CI/CD pipelines :
- GitHub Actions &rarr; GitHub
- Azure Pipelines &rarr; Azure DevOps
- GitLab Pipelines &rarr; GitLab

But you can also find some other third-party tools such as : 
- Jenkins
- ArgoCD (CD only, GitOps oriented)
- BitBucket Pipeline
- etc.

## Continuous Deployment

Continuous Deployment, or `CD`, is a process that allows deploying an artifact to an environment (dev, test, staging, production, etc.).

***CD pipelines*** could be directly triggered at the end of a CI pipeline or you could add some `guards` such as : manual validation, tests on artifact, wait for a schedule, you could think about **almost** anything (only time will limit your imagination :stuck_out_tongue:).

CD pipelines are usually split into two main parts : 
- provisioning the environment infrastructure
- deploying our artifact

... but they can be chained ! :smirk:

You could think about the following process :

:one: Developers are pushing their code to the main branch with some nice new features

:two: An artifact is made by running a CI pipeline on this branch

:three: A first CD pipeline deploys this package to a QA environment so that UI & Functional tests are made

:four: Testers put their stamp so a second CD pipeline is triggered to a staging environment

:five: Team is agreeing that our new version is now ready and a last CD pipeline is triggered to push our package to production environment 

Et voilà ! :sparkles:

> :bulb: CI/CD pipelines conception is tightly bound to the team / application size and the time-to-deliver a feature : every project could have a unique one.

## What will we do with ParkNDeploy then ?

The next steps of this workshop will aim to : 
- make you write IaC scripts to host both Frontend and Backend App
- make you write CD pipelines to execute IaC scripts and deploy our apps
- trigger your pipelines each time you push to your remote branches

We'll use : 
- `Azure` to host our infrastructure (in the cloud :cloud:)
- `GitHub Actions` as CI/CD pipeline tool
- `Bicep` as IaC tool (recommended one to provision Azure resources)

CI pipelines will voluntarily not be covered as we want to focus on deploying : we don't need any artifact checking process or anything else as the ParkNDeploy is already written and ready to go.

Nevertheless, you'll be suggested to create CI pipelines at the end as bonus exercises, to get closer to real-world processes :smirk:.

Still confusing ? Don't worry, and [let's deploy our backend API](./step1_deploy_backend.md) :sunglasses:.