# Step 4 : Further improvements

Below you'll find some suggestions to improve our project.

Those are split into two types : functionalities and refactorings.

As its name implies, it would be better to implement functionalities before thinking about refactorings but the choice is yours. :wink:

Stars number will indicate the difficulty.

Every suggested improvement comes with clue(s) to achieve it.

## New functionalities

:star: Trigger the deployment pipeline using git tag 

&rarr; In Git, a tag is a way to mark our source code and associate a version to it.

:bulb: You can restrict the tag to follow the semantic versioning : `MAJOR.MINOR.PATCH` , where MAJOR, MINOR and PATCH are a digit from 0 to 9.

:star::star: Create a CI Pipeline specific for Pull Requests

&rarr; The pipeline should **only** be triggered when a pull request is created

&rarr; The pipeline would (in parallel or sequentially) : 
- For Frontend app :
  - build the react app  
  - run the linting script 
  
  :bulb: See package.json file ... :eyes:

- For Backend app :
  - [build the dotnet app in release mode](https://learn.microsoft.com/en-us/dotnet/core/tools/dotnet-build)

&rarr; This aims to have a minimal check (the solution compiles) when someone is making a pull request on your repository before reviewing the code and merging it :wink:

:star::star: Create the CI Pipeline for releases and connect it to our CD Pipeline

&rarr; At this step, CI release pipeline could just be single or multiple jobs (for both frontend & backend) executed before CD pipeline Jobs. Splitting into two distinct workflows is a further refactoring step.

&rarr; The CI release pipeline would (in parallel or sequentially) : 
- For Frontend app :
  - build the react app
  - create and push the artifact
- For Backend app :
  - publish the dotnet app
  - create and push the artifact

&rarr; The CD pipeline should be automatically triggered when your CI pipeline has ended

&rarr; The CD pipeline should download the previously uploaded artifacts instead of building it

:star::star::star: Display the app version in the Frontend app

&rarr; You need to be able to trigger your pipeline by a tag, in order to get the version

&rarr; You don't necessarily need to have a CI release pipeline implemented but you can

&rarr; You need to pass, somehow, the version to the App in order to display it, the [frontend README file](../frontend/README.md) might give you some clues ... :eyes:

:star::star::star::star: The displayed package version should be consistent with your repository.

&rarr; Means we can see the version in source code somehow 

## Refactorings

:star: Match the least privilege principle 

&rarr; Refactor the permissions to be retrieved only when needed (not on workflow level here ... :eyes:)

:star::star: Split your CI and CD pipeline into two workflows

&rarr; A tag should trigger CI workflow and this workflow should trigger CD workflow if it passes

:bulb: Test the two possibilities and analyze pros and cons :
- workflow_run
- workflow_call

:warning: workflow_run only triggers when the triggered workflow file is on the default branch.

When you're done, compare your findings with this [article](https://jiminbyun.medium.com/github-actions-workflow-run-vs-workflow-call-3f1a5c6e19d4). :eyes:

:star::star::star: Allow the developer team to trigger the CD pipeline manually by specifying either an artifact or a previous CI run_id.

&rarr; Remember that workflow_dispatch only shows up in GitHub UI for workflows on the default branch. From another branch, use GitHub CLI (`gh workflow run <workflow> --ref <branch>`) : it only works once GitHub knows the workflow, meaning it is on the default branch or has already been triggered by another event (otherwise you'll get a 404).

## Next Level

:star::star::star::star::star: Allow the developer team to deploy either on :
- production environment (current behavior)
- dev environment

If the workflow is triggered by a tag &rarr; it should match the following pattern : X.Y.Z-rc-XXXX

&rarr; Solution should keep all previous features

&rarr; Don't forget secrets and azure things ... :eyes:

## End of the workshop

Once you have finished the exercises and sent your fork to your teacher, [clean up your Azure subscription](azure_cleanup.md). :broom: