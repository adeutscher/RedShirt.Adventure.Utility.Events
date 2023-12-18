# RedShirt.Adventure.Utility.Events

## CI/CD Pipelines

This project contains the following CI/CD templates:

* `pipeline-build.yaml`
    * This pipeline is run when the library is validated in Azure Devops
* `pipeline-prerelease.yaml`
    * This is run automatically when a pull request is completed
      or run manually by a developer to create a development release of
      the library.
* `pipeline-release.yaml`
    * This is run manually by a developer to publish the contents of the `develop`
      branch as a formal release.
